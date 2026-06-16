using EmployeeApi.Models;

namespace EmployeeApi.Delegates;


public delegate void EmployeeActionHandler(Employee employee, string action);

public static class EmployeeNotifications
{
    
    public static void LogToConsole(Employee employee, string action)
    {
        Console.WriteLine($"[LOG] {action}: {employee.Name} (Id: {employee.Id})");
    }

    
    public static void SendEmailNotification(Employee employee, string action)
    {
        Console.WriteLine($"[EMAIL] Notification sent for {action}: {employee.Name} → {employee.Email}");
    }

  
    public static void AuditTrail(Employee employee, string action)
    {
        Console.WriteLine($"[AUDIT] {DateTime.Now:HH:mm:ss} | {action} | Employee: {employee.Name} | Salary: {employee.Salary:C}");
    }
}
