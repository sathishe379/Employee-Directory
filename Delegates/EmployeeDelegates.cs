using EmployeeApi.Models;

namespace EmployeeApi.Delegates;

// DELEGATE = type-safe function signature (like TS function type)
// TS: type EmployeeActionHandler = (employee: Employee, action: string) => void
// Any method matching this signature can be assigned to this delegate
// WHY: type safety + multicast (one delegate fires MULTIPLE handlers via +=)
// Built-in alternatives: Action<T> (no return), Func<T,R> (with return), Predicate<T> (returns bool)
public delegate void EmployeeActionHandler(Employee employee, string action);

// STATIC CLASS = utility container, cannot be instantiated (no "new")
// JS: like a module with exported functions (no class instance needed)
// All 3 methods match the delegate signature → can subscribe via +=
public static class EmployeeNotifications 
{
    // Handler #1: logs to console
    public static void LogToConsole(Employee employee, string action)
    {
        Console.WriteLine($"[LOG] {action}: {employee.Name} (Id: {employee.Id})");
    }

    // Handler #2: simulates email notification
    public static void SendEmailNotification(Employee employee, string action)
    {
        Console.WriteLine($"[EMAIL] Notification sent for {action}: {employee.Name} → {employee.Email}");
    }

    // Handler #3: audit trail with timestamp
    // All 3 fire in subscription order when _actionHandler?.Invoke() is called
    public static void AuditTrail(Employee employee, string action)
    {
        Console.WriteLine($"[AUDIT] {DateTime.Now:HH:mm:ss} | {action} | Employee: {employee.Name} | Salary: {employee.Salary:C}");
    }
}
