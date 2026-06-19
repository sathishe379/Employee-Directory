using EmployeeApi.Delegates;
using EmployeeApi.Models;

namespace EmployeeApi.Interfaces;

// INTERFACE = Contract — defines WHAT methods exist, not HOW they work
// Any class that says ": IEmployeeService" MUST implement all these methods
// WHY: swap implementations easily (memory → database), mock for testing
// JS: like TS interface — but C# enforces at runtime, TS erases at compile

// ╔═══════════════════════════════════════════════════════════════════╗
// ║  ASYNC/AWAIT in Interfaces                                       ║
// ║                                                                   ║
// ║  Task<T>  = JS Promise<T> — represents a future value            ║
// ║  Task     = JS Promise<void> — future completion, no value       ║
// ║                                                                   ║
// ║  WHY async in interface?                                          ║
// ║  → Implementation might talk to DB, HTTP, file system             ║
// ║  → Caller doesn't know if implementation is fast or slow          ║
// ║  → Task<T> allows both sync (Task.FromResult) and async (await)  ║
// ║                                                                   ║
// ║  JS:  interface IService { getAll(): Promise<Employee[]> }        ║
// ║  C#:  Task<List<Employee>> GetAllAsync()                          ║
// ║                                                                   ║
// ║  NAMING: Async suffix is a C# convention (like Sync suffix in JS)║
// ╚═══════════════════════════════════════════════════════════════════╝
public interface IEmployeeService
{
    // CRUD operations — Task<T> = Promise<T> (future value)
    Task<List<Employee>> GetAllAsync();
    Task<Employee?> GetByIdAsync(int id);               // Task<Employee?> = Promise<Employee | null>
    Task<Employee> AddAsync(Employee employee);
    Task<Employee?> UpdateAsync(int id, Employee employee);
    Task<bool> DeleteAsync(int id);

    // POLYMORPHISM: each employee type returns different role & bonus
    Task<List<object>> GetRolesAndBonusesAsync();

    // DELEGATE: Func<Employee, bool> = function as parameter (JS: (e) => boolean)
    Task<List<Employee>> FilterAsync(Func<Employee, bool> predicate);

    // DELEGATE: subscribe to employee events (like addEventListener)
    // NOTE: No async needed — subscribing is instant, not I/O
    void OnEmployeeAction(EmployeeActionHandler handler);
}
