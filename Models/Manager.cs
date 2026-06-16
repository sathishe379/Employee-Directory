namespace EmployeeApi.Models;


//   INHERITANCE
//  POLYMORPHISM  
public class Manager : Employee
{
   
    public int TeamSize { get; set; }

    //  This is POLYMORPHISM 
    public override string GetRole() => "Manager";

    public override decimal CalculateBonus()
        => (Salary * 0.20m) + (TeamSize * 5000m);
}
