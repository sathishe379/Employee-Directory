namespace EmployeeApi.Models;


//  INHERITANCE                   
//   POLYMORPHISM    


public class Developer : Employee
{
    
    public string ProgrammingLanguage { get; set; } = "C#";
    public string? GitHubProfile { get; set; }

    //  POLYMORPHISM: Same method name, different result
    public override string GetRole() => $"Developer ({ProgrammingLanguage})";

   
    public override decimal CalculateBonus() => Salary * 0.15m;
}
