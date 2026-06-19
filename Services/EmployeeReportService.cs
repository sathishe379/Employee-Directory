using EmployeeApi.Interfaces;
using EmployeeApi.Models;

namespace EmployeeApi.Services;

// ╔═══════════════════════════════════════════════════════════════════╗
// ║  LINQ = Language Integrated Query                               ║
// ║  Think of it as: lodash/Ramda BUILT INTO the language           ║
// ║                                                                  ║
// ║  JS Array Methods  →  C# LINQ Methods                           ║
// ║  .filter()         →  .Where()                                   ║
// ║  .map()            →  .Select()                                  ║
// ║  .reduce()         →  .Aggregate()                               ║
// ║  .find()           →  .FirstOrDefault()                          ║
// ║  .some()           →  .Any()                                     ║
// ║  .every()          →  .All()                                     ║
// ║  .sort()           →  .OrderBy() / .OrderByDescending()          ║
// ║  .slice(s, e)      →  .Skip(s).Take(count)                      ║
// ║  Object.groupBy()  →  .GroupBy()                                 ║
// ║  .flatMap()        →  .SelectMany()                              ║
// ║  .length           →  .Count()                                   ║
// ║  Math.max(...arr)  →  .Max()                                     ║
// ║  Math.min(...arr)  →  .Min()                                     ║
// ║                                                                  ║
// ║  KEY DIFFERENCE: LINQ is LAZY (deferred execution)              ║
// ║  .Where() doesn't run until you call .ToList() or iterate       ║
// ║  JS .filter() runs immediately and returns a new array           ║
// ╚═══════════════════════════════════════════════════════════════════╝
public class EmployeeReportService : IEmployeeReportService
{
    private readonly IEmployeeService _employeeService;

    public EmployeeReportService(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    // ─────────────────────────────────────────────────────────────────
    // 1. GroupBy + Aggregate
    // ─────────────────────────────────────────────────────────────────
    // JS: Object.groupBy(employees, e => e.department)
    //     then: Object.entries(groups).map(([dept, emps]) => ({
    //       department: dept,  
    //       count: emps.length,
    //       avgSalary: emps.reduce((s, e) => s + e.salary, 0) / emps.length
    //     }))
    //
    // C# LINQ does this in a clean chain:

    // ╔═══════════════════════════════════════════════════════════════╗
    // ║  async Task<T> = JS async function(): Promise<T>            ║
    // ║  await = "pause here, release thread, resume when done"      ║
    // ║  JS: const employees = await service.getAll()                ║
    // ║  C#: var employees = await _employeeService.GetAllAsync()    ║
    // ╚═══════════════════════════════════════════════════════════════╝
    public async Task<List<object>> GetDepartmentSummaryAsync()
    {
        // await = pause and get the result from the Task (like JS await on Promise)
        var employees = await _employeeService.GetAllAsync();

        return employees

            // GroupBy = JS Object.groupBy()
            // Returns IEnumerable<IGrouping<Department, Employee>>
            // Each group has a .Key (department) and is iterable (list of employees)
            .GroupBy(e => e.Department)

            // Select = JS .map() — transform each group into a summary object
            .Select(group => new
            {
                Department = group.Key.ToString(),  // group.Key = the department enum value
                Count = group.Count(),              // JS: group.length
                AverageSalary = group.Average(e => e.Salary),  // JS: reduce + divide
                MinSalary = group.Min(e => e.Salary),          // JS: Math.min(...salaries)
                MaxSalary = group.Max(e => e.Salary),          // JS: Math.max(...salaries)
                TotalSalary = group.Sum(e => e.Salary)         // JS: reduce((sum, e) => sum + e.salary, 0)
            })

            // OrderByDescending = sort by count, highest first
            // JS: .sort((a, b) => b.count - a.count)
            .OrderByDescending(s => s.Count)

            .ToList<object>();  // ToList() = EXECUTE the query (deferred until now!)
    }

    // ─────────────────────────────────────────────────────────────────
    // 2. Custom Range Grouping (salary bands)
    // ─────────────────────────────────────────────────────────────────
    public async Task<List<object>> GetSalaryDistributionAsync()
    {
        var employees = await _employeeService.GetAllAsync();

        return employees

            // GroupBy with a COMPUTED KEY — group by salary range
            // JS: you'd do something like:
            //   Object.groupBy(employees, e =>
            //     e.salary < 60000 ? "Under 60K" :
            //     e.salary < 80000 ? "60K-80K" : "80K+"
            //   )
            .GroupBy(e => e.Salary switch
            {
                < 60000 => "Under 60K",
                < 80000 => "60K - 80K",
                < 100000 => "80K - 100K",
                _ => "100K+"               // _ = default case (like JS default in switch)
            })
            .Select(group => new
            {
                SalaryBand = group.Key,
                Count = group.Count(),
                Employees = group.Select(e => e.Name).ToList()  // nested Select = nested .map()
            })
            .OrderBy(g => g.SalaryBand)    // OrderBy = sort ascending (JS: .sort())
            .ToList<object>();
    }

    // ─────────────────────────────────────────────────────────────────
    // 3. OrderByDescending + Take (Top N)
    // ─────────────────────────────────────────────────────────────────
    // JS: employees.sort((a, b) => b.salary - a.salary).slice(0, count)
    public async Task<List<object>> GetTopEarnersAsync(int count)
    {
        var employees = await _employeeService.GetAllAsync();

        return employees
            .OrderByDescending(e => e.Salary)
            .Take(count)
            .Select(e => new
            {
                e.Id,
                e.Name,
                e.Salary,
                Department = e.Department.ToString(),
                Role = e.GetRole()
            })
            .ToList<object>();
    }

    // ─────────────────────────────────────────────────────────────────
    // 4. Dynamic Where Chaining (flexible search)
    // ─────────────────────────────────────────────────────────────────
    // async + await: first get data from service, then filter in-memory
    // WITH DATABASE: the Where() would translate to SQL WHERE clauses!
    public async Task<List<Employee>> SearchEmployeesAsync(string? name, Department? dept, decimal? minSalary, bool? isActive)
    {
        // await = get the list from service (could be DB call in future)
        var employees = await _employeeService.GetAllAsync();
        IEnumerable<Employee> query = employees;

        if (!string.IsNullOrEmpty(name))
            query = query.Where(e => e.Name.Contains(name, StringComparison.OrdinalIgnoreCase));

        if (dept.HasValue)
            query = query.Where(e => e.Department == dept.Value);

        if (minSalary.HasValue)
            query = query.Where(e => e.Salary >= minSalary.Value);

        if (isActive.HasValue)
            query = query.Where(e => e.IsActive == isActive.Value);

        return query.ToList();
    }

    // ─────────────────────────────────────────────────────────────────
    // 5. Select with Polymorphism (bonus report)
    // ─────────────────────────────────────────────────────────────────
    public async Task<List<object>> GetBonusReportAsync()
    {
        var employees = await _employeeService.GetAllAsync();

        return employees
            .Where(e => e.IsActive)
            .OrderByDescending(e => e.CalculateBonus())
            .Select(e => new
            {
                e.Id,
                e.Name,
                Type = e.GetType().Name,
                Role = e.GetRole(),
                e.Salary,
                Bonus = e.CalculateBonus(),
                TotalCompensation = e.Salary + e.CalculateBonus(),
                BonusPercentage = Math.Round((double)(e.CalculateBonus() / e.Salary * 100), 1)
            })
            .ToList<object>();
    }

    // ─────────────────────────────────────────────────────────────────
    // 6. OrderBy + ThenBy (multi-column sort)
    // ─────────────────────────────────────────────────────────────────
    public async Task<List<object>> GetJoiningTimelineAsync()
    {
        var employees = await _employeeService.GetAllAsync();

        return employees
            .OrderBy(e => e.JoiningDate)
            .ThenBy(e => e.Name)
            .Select((e, index) => new
            {
                Order = index + 1,
                e.Name,
                JoinedOn = e.JoiningDate.ToString("yyyy-MM-dd"),
                Department = e.Department.ToString(),
                YearsWithCompany = Math.Round((DateTime.Now - e.JoiningDate).TotalDays / 365.25, 1),
                e.IsActive
            })
            .ToList<object>();
    }

    // ─────────────────────────────────────────────────────────────────
    // 7. Aggregate Functions (overall stats)
    // ─────────────────────────────────────────────────────────────────
    public async Task<object> GetSalaryStatsAsync()
    {
        var employees = await _employeeService.GetAllAsync();

        return new
        {
            TotalEmployees = employees.Count,
            ActiveEmployees = employees.Count(e => e.IsActive),
            TotalSalaryBudget = employees.Sum(e => e.Salary),
            AverageSalary = employees.Average(e => e.Salary),
            MedianSalary = GetMedian(employees.Select(e => e.Salary).OrderBy(s => s).ToList()),
            HighestSalary = employees.Max(e => e.Salary),
            LowestSalary = employees.Min(e => e.Salary),
            HighestPaid = employees.MaxBy(e => e.Salary)?.Name,
            LowestPaid = employees.MinBy(e => e.Salary)?.Name,
            HasInactiveEmployees = employees.Any(e => !e.IsActive),
            AllHaveEmail = employees.All(e => !string.IsNullOrEmpty(e.Email)),
            DepartmentCount = employees.Select(e => e.Department).Distinct().Count()
        };
    }

    // ─────────────────────────────────────────────────────────────────
    // 8. Skip + Take (pagination)
    // ─────────────────────────────────────────────────────────────────
    public async Task<object> GetPagedAsync(int page, int pageSize)
    {
        var allEmployees = await _employeeService.GetAllAsync();
        var totalCount = allEmployees.Count;
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

        var items = allEmployees
            .OrderBy(e => e.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new
            {
                e.Id,
                e.Name,
                e.Salary,
                Department = e.Department.ToString(),
                e.IsActive
            })
            .ToList();

        return new
        {
            Data = items,
            Meta = new
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasNextPage = page < totalPages,
                HasPreviousPage = page > 1
            }
        };
    }

    // Helper: calculate median (no built-in LINQ method for this)
    private static decimal GetMedian(List<decimal> sorted)
    {
        if (sorted.Count == 0) return 0;
        int mid = sorted.Count / 2;
        return sorted.Count % 2 == 0
            ? (sorted[mid - 1] + sorted[mid]) / 2
            : sorted[mid];
    }
}
