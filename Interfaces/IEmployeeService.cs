using EmployeeApi.Delegates;
using EmployeeApi.Models;

namespace EmployeeApi.Interfaces;

// INTERFACE = Contract — defines WHAT methods exist, not HOW they work
// Any class that says ": IEmployeeService" MUST implement all these methods
// WHY: swap implementations easily (memory → database), mock for testing
// JS: like TS interface — but C# enforces at runtime, TS erases at compile
public interface IEmployeeService
{
    // CRUD operations — implementing class provides the actual logic
    List<Employee> GetAll();
    Employee? GetById(int id);               // ? = can return null if not found
    Employee Add(Employee employee);
    Employee? Update(int id, Employee employee);
    bool Delete(int id);

    // POLYMORPHISM: each employee type returns different role & bonus
    List<object> GetRolesAndBonuses();

    // DELEGATE: Func<Employee, bool> = function as parameter (JS: (e) => boolean)
    List<Employee> Filter(Func<Employee, bool> predicate);

    // DELEGATE: subscribe to employee events (like addEventListener)
    void OnEmployeeAction(EmployeeActionHandler handler);
}
