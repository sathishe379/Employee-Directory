using EmployeeApi.Delegates;
using EmployeeApi.Interfaces;
using EmployeeApi.Models;

namespace EmployeeApi.Services;

// CLASS implements INTERFACE — must provide all methods from IEmployeeService
// JS: class EmployeeService implements IEmployeeService { }

// ╔═══════════════════════════════════════════════════════════════════╗
// ║  ASYNC/AWAIT Implementation Patterns                             ║
// ║                                                                   ║
// ║  Pattern 1: Task.FromResult(value)                                ║
// ║  → Wraps a sync result in a Task (no actual async work)           ║
// ║  → Use when: data is in-memory, no I/O needed                     ║
// ║  → JS: Promise.resolve(value)                                     ║
// ║                                                                   ║
// ║  Pattern 2: async + await                                         ║
// ║  → Real async — thread released during await                      ║
// ║  → Use when: calling DB, HTTP, file system                        ║
// ║  → JS: async function() { return await fetch(...) }               ║
// ║                                                                   ║
// ║  This service uses Pattern 1 (in-memory data).                    ║
// ║  When you swap to Entity Framework, change to Pattern 2.          ║
// ╚═══════════════════════════════════════════════════════════════════╝
public class EmployeeService : IEmployeeService
{
    // ENCAPSULATION: private = only this class can access, readonly = can't reassign
    private readonly List<Employee> _employees = new();

    // DELEGATE: stores event subscribers (like JS eventEmitter)
    private EmployeeActionHandler? _actionHandler;

    // CONSTRUCTOR: runs when "new EmployeeService()" is called
    public EmployeeService()
    {
        // OBJECTS: creating instances using object initializer { } syntax
        // POLYMORPHISM: one List<Employee> holds Manager, Developer, Employee — all fit!
        _employees.AddRange(new Employee[]
        {
            new Manager
            {
                Id = 1,
                Name = "Sathish",
                Email = "sathish@example.com",
                Salary = 95000m,
                IsActive = true,
                JoiningDate = new DateTime(2020, 3, 15),
                Department = Department.Engineering,
                TeamSize = 8
            },
            new Developer
            {
                Id = 2,
                Name = "Priya",
                Email = "priya@example.com",
                Salary = 82000m,
                IsActive = true,
                JoiningDate = new DateTime(2022, 6, 10),
                Department = Department.Engineering,
                ProgrammingLanguage = "C#",
                GitHubProfile = "github.com/priya"
            },
            new Employee
            {
                Id = 3,
                Name = "Ravi",
                Email = "ravi@example.com",
                Salary = 65000m,
                IsActive = true,
                JoiningDate = new DateTime(2023, 1, 20),
                Department = Department.HR
            },
            new Developer
            {
                Id = 4,
                Name = "Anita",
                Email = "anita@example.com",
                Salary = 78000m,
                IsActive = true,
                JoiningDate = new DateTime(2021, 9, 5),
                Department = Department.Engineering,
                ProgrammingLanguage = "Python",
                GitHubProfile = "github.com/anita"
            },
            new Manager
            {
                Id = 5,
                Name = "Karthik",
                Email = "karthik@example.com",
                Salary = 105000m,
                IsActive = true,
                JoiningDate = new DateTime(2019, 1, 10),
                Department = Department.Sales,
                TeamSize = 12
            },
            new Employee
            {
                Id = 6,
                Name = "Deepa",
                Email = "deepa@example.com",
                Salary = 58000m,
                IsActive = false,
                JoiningDate = new DateTime(2024, 3, 1),
                Department = Department.Marketing
            },
            new Developer
            {
                Id = 7,
                Name = "Vijay",
                Email = "vijay@example.com",
                Salary = 91000m,
                IsActive = true,
                JoiningDate = new DateTime(2021, 4, 20),
                Department = Department.Engineering,
                ProgrammingLanguage = "JavaScript",
                GitHubProfile = "github.com/vijay"
            },
            new Employee
            {
                Id = 8,
                Name = "Meena",
                Email = "meena@example.com",
                Salary = 72000m,
                IsActive = true,
                JoiningDate = new DateTime(2022, 11, 15),
                Department = Department.Finance
            }
        });
    }

    // Task.FromResult() = JS Promise.resolve() — wrap sync value in a Task
    // WHY: Interface requires Task<T>, but we have no I/O to await
    // WHEN YOU ADD A DATABASE: replace with "return await _db.Employees.ToListAsync();"
    public Task<List<Employee>> GetAllAsync() => Task.FromResult(_employees);

    // FirstOrDefault = find first match or null (JS: .find())
    // Task.FromResult wraps the sync result for the async interface
    public Task<Employee?> GetByIdAsync(int id) =>
        Task.FromResult(_employees.FirstOrDefault(e => e.Id == id));

    // ─── WITH DATABASE (future): ───────────────────────────────────
    // public async Task<Employee?> GetByIdAsync(int id)
    // {
    //     return await _db.Employees.FindAsync(id);
    //     //     ^^^^^ thread RELEASED here, resumes when DB responds
    //     //     JS: const emp = await db.query("SELECT * WHERE id = ?", [id])
    // }
    // ────────────────────────────────────────────────────────────────

    public Task<Employee> AddAsync(Employee employee)
    {
        employee.Id = _employees.Count > 0 ? _employees.Max(e => e.Id) + 1 : 1;
        _employees.Add(employee);

        // DELEGATE: ?. = only call if not null, fires ALL subscribed handlers
        _actionHandler?.Invoke(employee, "CREATED");

        return Task.FromResult(employee);
        // WITH DATABASE: await _db.Employees.AddAsync(employee);
        //                await _db.SaveChangesAsync();
    }

    public Task<Employee?> UpdateAsync(int id, Employee updated)
    {
        var employee = _employees.FirstOrDefault(e => e.Id == id);
        if (employee is null) return Task.FromResult<Employee?>(null);
        // Task.FromResult<Employee?>(null) — must specify type when returning null
        // JS: return Promise.resolve(null)

        // ENCAPSULATION: these go through validated setters
        employee.Name = updated.Name;
        employee.Email = updated.Email;
        employee.Salary = updated.Salary;
        employee.IsActive = updated.IsActive;
        employee.Department = updated.Department;

        _actionHandler?.Invoke(employee, "UPDATED");

        return Task.FromResult<Employee?>(employee);
    }

    public Task<bool> DeleteAsync(int id)
    {
        var employee = _employees.FirstOrDefault(e => e.Id == id);
        if (employee is null) return Task.FromResult(false);

        _employees.Remove(employee);

        _actionHandler?.Invoke(employee, "DELETED");

        return Task.FromResult(true);
    }

    // POLYMORPHISM: GetRole() and CalculateBonus() return different results
    // per type — no if/else needed, C# picks the right override automatically
    public Task<List<object>> GetRolesAndBonusesAsync()
    {
        // Select = JS .map(), anonymous type new { } = JS object literal { }
        var result = _employees.Select(e => new
        {
            e.Id,
            e.Name,
            Type = e.GetType().Name,         // "Manager", "Developer", "Employee"
            Role = e.GetRole(),              // POLYMORPHISM — correct override runs
            e.Salary,
            Bonus = e.CalculateBonus()       // POLYMORPHISM — different formula per type
        }).ToList<object>();

        return Task.FromResult(result);
    }

    // DELEGATE: Func<Employee, bool> = a function parameter (JS: (e) => boolean)
    // Where = JS .filter()
    public Task<List<Employee>> FilterAsync(Func<Employee, bool> predicate)
    {
        return Task.FromResult(_employees.Where(predicate).ToList());
    }

    // DELEGATE: += adds handler to chain — multiple handlers fire in order
    // JS: eventEmitter.on("action", handler)
    public void OnEmployeeAction(EmployeeActionHandler handler)
    {
        _actionHandler += handler;
    }
}
