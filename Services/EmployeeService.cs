using EmployeeApi.Delegates;
using EmployeeApi.Interfaces;
using EmployeeApi.Models;

namespace EmployeeApi.Services;

// CLASS implements INTERFACE — must provide all methods from IEmployeeService
// JS: class EmployeeService implements IEmployeeService { }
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

    // => is shorthand for { return ...; }  (JS: arrow function)
    public List<Employee> GetAll() => _employees;

    // FirstOrDefault = find first match or null (JS: .find())
    public Employee? GetById(int id) => _employees.FirstOrDefault(e => e.Id == id);

    public Employee Add(Employee employee)
    {
        employee.Id = _employees.Count > 0 ? _employees.Max(e => e.Id) + 1 : 1;
        _employees.Add(employee);

        // DELEGATE: ?. = only call if not null, fires ALL subscribed handlers
        _actionHandler?.Invoke(employee, "CREATED");

        return employee;
    }

    public Employee? Update(int id, Employee updated)
    {
        var employee = GetById(id);         // var = type inference (like TS auto-infer)
        if (employee is null) return null;

        // ENCAPSULATION: these go through validated setters
        employee.Name = updated.Name;
        employee.Email = updated.Email;
        employee.Salary = updated.Salary;
        employee.IsActive = updated.IsActive;
        employee.Department = updated.Department;

        _actionHandler?.Invoke(employee, "UPDATED");

        return employee;
    }

    public bool Delete(int id)
    {
        var employee = GetById(id);
        if (employee is null) return false;

        _employees.Remove(employee);

        _actionHandler?.Invoke(employee, "DELETED");

        return true;
    }

    // POLYMORPHISM: GetRole() and CalculateBonus() return different results
    // per type — no if/else needed, C# picks the right override automatically
    public List<object> GetRolesAndBonuses()
    {
        // Select = JS .map(), anonymous type new { } = JS object literal { }
        return _employees.Select(e => new
        {
            e.Id,
            e.Name,
            Type = e.GetType().Name,         // "Manager", "Developer", "Employee"
            Role = e.GetRole(),              // POLYMORPHISM — correct override runs
            e.Salary,
            Bonus = e.CalculateBonus()       // POLYMORPHISM — different formula per type
        }).ToList<object>();
    }

    // DELEGATE: Func<Employee, bool> = a function parameter (JS: (e) => boolean)
    // Where = JS .filter()
    public List<Employee> Filter(Func<Employee, bool> predicate)
    {
        return _employees.Where(predicate).ToList();
    }

    // DELEGATE: += adds handler to chain — multiple handlers fire in order
    // JS: eventEmitter.on("action", handler)
    public void OnEmployeeAction(EmployeeActionHandler handler)
    {
        _actionHandler += handler;
    }
}
