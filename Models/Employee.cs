namespace EmployeeApi.Models;

public class Employee
{
   

    // int      
    public int Id { get; set; }

    // string   
    public string Name { get; set; } = string.Empty;

    // string?   
    public string? Email { get; set; }

    // decimal  
    public decimal Salary { get; set; }

    // bool      
    public bool IsActive { get; set; }

    // DateTime  
    public DateTime JoiningDate { get; set; }

    // enum     
    public Department Department { get; set; }
    
}
