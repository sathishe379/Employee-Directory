using EmployeeApi.Models;

namespace EmployeeApi.Interfaces;

// ===== WHAT IS AN INTERFACE? =====
//
// Think of it like a JOB DESCRIPTION:
//   → It lists WHAT methods a class MUST have
//   → It does NOT contain any logic (no method body)
//   → Any class that "implements" this interface MUST write code for ALL methods
//
// WHY USE IT?
//   → Program.cs talks to IEmployeeService (the interface)
//   → It doesn't know or care about EmployeeService (the class)
//   → Tomorrow you can swap EmployeeService with DatabaseEmployeeService
//     and Program.cs doesn't change at all!
//
// NAMING RULE: Always start with "I" → IEmployeeService

public interface IEmployeeService
{
    // Each line = a method signature (name + parameters + return type)
    // No curly braces {} — just semicolons ;

    List<Employee> GetAll();                        // Returns list of all employees

    Employee? GetById(int id);                      // Returns one employee or null

    Employee Add(Employee employee);                // Adds and returns the new employee

    Employee? Update(int id, Employee employee);    // Updates and returns, or null if not found

    bool Delete(int id);                            // Returns true if deleted, false if not found
}
