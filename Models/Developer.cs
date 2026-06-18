namespace EmployeeApi.Models;

// INHERITANCE: Developer IS-A Employee — gets all Employee properties for free
// JS: class Developer extends Employee { }
// C#: class Developer : Employee { }
public class Developer : Employee
{
    // Extra properties — only Developer has these
    public string ProgrammingLanguage { get; set; } = "C#";
    public string? GitHubProfile { get; set; }

    // POLYMORPHISM: override = replace parent's version with our own
    // Employee.GetRole() → "Employee"
    // Developer.GetRole() → "Developer (C#)"  ← this runs instead
    public override string GetRole() => $"Developer ({ProgrammingLanguage})";

    // Different bonus: 15% instead of Employee's 10%
    // C# picks the right version at runtime based on actual object type
    public override decimal CalculateBonus() => Salary * 0.15m;
}
