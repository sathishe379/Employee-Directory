using EmployeeApi.Delegates;
using EmployeeApi.Interfaces;
using EmployeeApi.Models;

namespace EmployeeApi.Services;



public class EmployeeService : IEmployeeService
{
    // ENCAPSULATION: Private list — hidden from outside 
    private readonly List<Employee> _employees = new();

    // ── DELEGATE: Stores subscribed notification handlers ──
    private EmployeeActionHandler? _actionHandler;

    public EmployeeService()
    {
      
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
            }
        });
    }

    public List<Employee> GetAll() => _employees;

    public Employee? GetById(int id) => _employees.FirstOrDefault(e => e.Id == id);

    public Employee Add(Employee employee)
    {
        employee.Id = _employees.Count > 0 ? _employees.Max(e => e.Id) + 1 : 1;
        _employees.Add(employee);

        _actionHandler?.Invoke(employee, "CREATED");

        return employee;
    }

    public Employee? Update(int id, Employee updated)
    {
        var employee = GetById(id);
        if (employee is null) return null;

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

  
    public List<object> GetRolesAndBonuses()
    {
        return _employees.Select(e => new
        {
            e.Id,
            e.Name,
            Type = e.GetType().Name,       
            Role = e.GetRole(),             
            e.Salary,
            Bonus = e.CalculateBonus()      
        }).ToList<object>();
    }

    
    public List<Employee> Filter(Func<Employee, bool> predicate)
    {
        return _employees.Where(predicate).ToList();
    }

    
    
    public void OnEmployeeAction(EmployeeActionHandler handler)
    {
        _actionHandler += handler;  
    }
}
