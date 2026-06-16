namespace EmployeeApi.Models;



public class Employee
{
    public int Id { get; set; }

    
    private string _name = string.Empty;
    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name cannot be empty");
            _name = value;
        }
    }

    public string? Email { get; set; }

   
    private decimal _salary;
    public decimal Salary
    {
        get => _salary;
        set
        {
            if (value < 0)
                throw new ArgumentException("Salary cannot be negative");
            _salary = value;
        }
    }

    public bool IsActive { get; set; }
    public DateTime JoiningDate { get; set; }
    public Department Department { get; set; }

   
    public virtual string GetRole() => "Employee";

   
    public virtual decimal CalculateBonus() => Salary * 0.10m; 
}
