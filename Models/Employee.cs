namespace EmployeeApi.Models;

// CLASS = Blueprint for creating objects
// JS: class Employee { } — same idea, C# adds type safety
public class Employee
{
    // ─── DATA TYPES ───
    // C# requires a type for every variable (JS: let x = anything)

    public int Id { get; set; }                 // int = whole number (JS: number)

    // ─── ENCAPSULATION ───
    // Hide data (private) + control access (public property with validation)
    // JS: like useState() — can't set state directly, must go through setter

    private string _name = string.Empty;        // private = only this class can access
    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name cannot be empty");
            _name = value;                      // only valid data gets in
        }
    }

    public string? Email { get; set; }          // ? = can be null (JS: everything is nullable)

    private decimal _salary;                    // decimal = precise money type (JS number = float, imprecise!)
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

    public bool IsActive { get; set; }          // bool = true/false (same as JS)
    public DateTime JoiningDate { get; set; }   // DateTime = date+time (JS: new Date())
    public Department Department { get; set; }  // enum = fixed set of values (see Department.cs)

    // ─── POLYMORPHISM ───
    // virtual = "child classes CAN override this method"
    // JS: no keyword needed, you just redefine the method

    public virtual string GetRole() => "Employee";

    public virtual decimal CalculateBonus() => Salary * 0.10m;  // 10% default bonus
}
