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
    public List<object> GetDepartmentSummary()
    {
        return _employeeService.GetAll()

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
    // No direct JS equivalent — you'd need a complex reduce
    // C# LINQ makes this clean with a helper function in GroupBy
    public List<object> GetSalaryDistribution()
    {
        return _employeeService.GetAll()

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
    // C#: LINQ version — non-mutating (JS .sort() mutates the array!)
    public List<object> GetTopEarners(int count)
    {
        return _employeeService.GetAll()

            // OrderByDescending = sort high→low (non-mutating, returns new sequence)
            // JS .sort() MUTATES the original array — C# LINQ never mutates!
            .OrderByDescending(e => e.Salary)

            // Take = JS .slice(0, count) — get first N items
            .Take(count)

            // Select = JS .map() — shape the output
            .Select(e => new
            {
                e.Id,
                e.Name,
                e.Salary,
                Department = e.Department.ToString(),
                Role = e.GetRole()                     // POLYMORPHISM in LINQ
            })
            .ToList<object>();
    }

    // ─────────────────────────────────────────────────────────────────
    // 4. Dynamic Where Chaining (flexible search)
    // ─────────────────────────────────────────────────────────────────
    // This is WHERE LINQ shines vs JS:
    // You can BUILD a query step by step, adding .Where() conditionally
    //
    // JS: you'd chain .filter() calls or build a complex predicate:
    //   let result = employees;
    //   if (name) result = result.filter(e => e.name.includes(name));
    //   if (dept) result = result.filter(e => e.department === dept);
    //
    // C# LINQ: same pattern, but with DEFERRED EXECUTION
    // Nothing actually runs until .ToList() at the end!
    public List<Employee> SearchEmployees(string? name, Department? dept, decimal? minSalary, bool? isActive)
    {
        // Start with all employees — this is an IEnumerable (lazy, not executed yet)
        // JS: let query = employees  (but in C#, this is a lazy pipeline!)
        IEnumerable<Employee> query = _employeeService.GetAll();

        // Each .Where() ADDS a filter to the pipeline (doesn't execute)
        // JS: if (name) result = result.filter(...)

        if (!string.IsNullOrEmpty(name))
            query = query.Where(e => e.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
            // Contains with OrdinalIgnoreCase = case-insensitive search
            // JS: e.name.toLowerCase().includes(name.toLowerCase())

        if (dept.HasValue)
            query = query.Where(e => e.Department == dept.Value);
            // dept.HasValue = check if nullable has a value (JS: dept !== undefined)

        if (minSalary.HasValue)
            query = query.Where(e => e.Salary >= minSalary.Value);

        if (isActive.HasValue)
            query = query.Where(e => e.IsActive == isActive.Value);

        // .ToList() = NOW execute all the chained filters at once
        // DEFERRED EXECUTION: all Where() calls run in a SINGLE pass through the data
        // JS runs each .filter() separately = multiple passes = slower
        return query.ToList();
    }

    // ─────────────────────────────────────────────────────────────────
    // 5. Select with Polymorphism (bonus report)
    // ─────────────────────────────────────────────────────────────────
    // Select = JS .map() — transform each item into a new shape
    // Combined with polymorphic CalculateBonus() — each type calculates differently
    public List<object> GetBonusReport()
    {
        return _employeeService.GetAll()

            // Where = JS .filter() — only active employees
            .Where(e => e.IsActive)

            // OrderByDescending = sort by bonus amount (highest first)
            .OrderByDescending(e => e.CalculateBonus())

            // Select = JS .map() — shape each item
            .Select(e => new
            {
                e.Id,
                e.Name,
                Type = e.GetType().Name,               // "Manager", "Developer", "Employee"
                Role = e.GetRole(),                     // POLYMORPHISM
                e.Salary,
                Bonus = e.CalculateBonus(),             // POLYMORPHISM — different per type
                TotalCompensation = e.Salary + e.CalculateBonus(),
                BonusPercentage = Math.Round((double)(e.CalculateBonus() / e.Salary * 100), 1)
            })
            .ToList<object>();
    }

    // ─────────────────────────────────────────────────────────────────
    // 6. OrderBy + ThenBy (multi-column sort)
    // ─────────────────────────────────────────────────────────────────
    // JS: .sort((a, b) => a.joinDate - b.joinDate) — only sorts by ONE key easily
    // C#: .OrderBy().ThenBy() — chainable multi-column sort!
    public List<object> GetJoiningTimeline()
    {
        return _employeeService.GetAll()

            // OrderBy = primary sort (earliest first)
            .OrderBy(e => e.JoiningDate)

            // ThenBy = secondary sort (if dates are same, sort by name)
            // JS: you'd need a complex comparator function
            .ThenBy(e => e.Name)

            // Select = transform to timeline view
            .Select((e, index) => new       // Select with INDEX — (item, index) like JS .map((item, i) => ...)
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
    // JS: you'd use multiple .reduce() calls
    // C#: built-in .Sum(), .Average(), .Min(), .Max(), .Count() — no reduce needed!
    public object GetSalaryStats()
    {
        var employees = _employeeService.GetAll();

        return new
        {
            TotalEmployees = employees.Count,                    // JS: .length
            ActiveEmployees = employees.Count(e => e.IsActive),  // Count with predicate = JS .filter().length

            TotalSalaryBudget = employees.Sum(e => e.Salary),   // JS: .reduce((sum, e) => sum + e.salary, 0)
            AverageSalary = employees.Average(e => e.Salary),   // JS: total / count (manual)
            MedianSalary = GetMedian(employees.Select(e => e.Salary).OrderBy(s => s).ToList()),

            HighestSalary = employees.Max(e => e.Salary),       // JS: Math.max(...salaries)
            LowestSalary = employees.Min(e => e.Salary),        // JS: Math.min(...salaries)

            HighestPaid = employees.MaxBy(e => e.Salary)?.Name,    // MaxBy = find item with max value
            LowestPaid = employees.MinBy(e => e.Salary)?.Name,     // MinBy = find item with min value

            // Any = JS .some() — does ANY item match?
            HasInactiveEmployees = employees.Any(e => !e.IsActive),

            // All = JS .every() — do ALL items match?
            AllHaveEmail = employees.All(e => !string.IsNullOrEmpty(e.Email)),

            // Distinct departments
            DepartmentCount = employees.Select(e => e.Department).Distinct().Count()
            // Distinct = JS [...new Set(arr)] — removes duplicates
        };
    }

    // ─────────────────────────────────────────────────────────────────
    // 8. Skip + Take (pagination)
    // ─────────────────────────────────────────────────────────────────
    // JS: const page = items.slice((page-1) * size, page * size)
    // C#: items.Skip((page-1) * size).Take(size)
    // Skip = ignore first N items, Take = grab next N items
    public object GetPaged(int page, int pageSize)
    {
        var allEmployees = _employeeService.GetAll();
        var totalCount = allEmployees.Count;
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

        var items = allEmployees
            .OrderBy(e => e.Id)             // always sort before paging (consistent order)
            .Skip((page - 1) * pageSize)    // skip previous pages
            .Take(pageSize)                 // take only this page's items
            .Select(e => new
            {
                e.Id,
                e.Name,
                e.Salary,
                Department = e.Department.ToString(),
                e.IsActive
            })
            .ToList();

        // Return data + metadata (like a typical REST API response)
        // JS: { data: [...], meta: { page, pageSize, total, totalPages } }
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
