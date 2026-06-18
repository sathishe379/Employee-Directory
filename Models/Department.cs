namespace EmployeeApi.Models;

// ENUM = fixed set of named values (like TS enum)
// Prevents typos: Department.Engineering ✓ | "Enginering" ✗ (compile error)
// Each value is an integer underneath (HR=0, Engineering=1, etc.)
public enum Department
{
    HR,
    Engineering,
    Sales,
    Marketing,
    Finance
}
