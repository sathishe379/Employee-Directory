using EmployeeApi.Interfaces;
using EmployeeApi.Models;

namespace EmployeeApi.Services;



public class EmployeeService : IEmployeeService
{
   
    private readonly List<Employee> _employees = new()
    {
        new Employee
        {
            Id = 1,
            Name = "Sathish",
            Email = "sathish@example.com",
            Salary = 75000.50m,
            IsActive = true,
            JoiningDate = new DateTime(2023, 1, 15),
            Department = Department.Engineering
        },
        new Employee
        {
            Id = 2,
            Name = "Priya",
            Email = "priya@example.com",
            Salary = 82000.00m,
            IsActive = true,
            JoiningDate = new DateTime(2022, 6, 10),
            Department = Department.HR
        }
    };

   
    public List<Employee> GetAll()
    {
        return _employees;
    }

  
    public Employee? GetById(int id)
    {
        return _employees.FirstOrDefault(e => e.Id == id);
    }

    
    public Employee Add(Employee employee)
    {
        employee.Id = _employees.Count > 0 ? _employees.Max(e => e.Id) + 1 : 1;
        _employees.Add(employee);
        return employee;
    }

  
    public Employee? Update(int id, Employee updated)
    {
        var employee = GetById(id);    // Reuse our own method!
        if (employee is null) return null;

        employee.Name = updated.Name;
        employee.Email = updated.Email;
        employee.Salary = updated.Salary;
        employee.IsActive = updated.IsActive;
        employee.Department = updated.Department;
        return employee;
    }

    
    public bool Delete(int id)
    {
        var employee = GetById(id);
        if (employee is null) return false;

        _employees.Remove(employee);
        return true;
    }
}
