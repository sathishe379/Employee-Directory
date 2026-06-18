using EmployeeApi.Models;

namespace EmployeeApi.Utilities;

// ╔═══════════════════════════════════════════════════════════════════════╗
// ║  EXCEPTION HANDLING, VALIDATION, NULL SAFETY & DEFENSIVE CODING     ║
// ║                                                                      ║
// ║  JS Comparison:                                                      ║
// ║  try/catch        →  try/catch/finally (same idea, C# adds finally) ║
// ║  throw new Error  →  throw new Exception (typed exceptions!)        ║
// ║  undefined/null   →  null (only one, not two!)                      ║
// ║  optional chain?. →  ?. (null-conditional, same syntax!)            ║
// ║  ?? fallback      →  ?? (null-coalescing, same syntax!)             ║
// ║  no equivalent    →  ArgumentNullException.ThrowIfNull()            ║
// ╚═══════════════════════════════════════════════════════════════════════╝

public static class DefensiveCodingExamples
{
    // ═══════════════════════════════════════════════════════════════════
    // 1. EXCEPTION HANDLING — try/catch/finally + custom exceptions
    // ═══════════════════════════════════════════════════════════════════

    // JS: try { riskyCode() } catch(err) { console.log(err.message) }
    // C#: same pattern but you can catch SPECIFIC exception types

    public static Employee? SafeGetEmployee(List<Employee> employees, int id)
    {
        try
        {
            // This could throw if list is null or index out of range
            var employee = employees.First(e => e.Id == id);
            return employee;
        }
        catch (ArgumentNullException ex)
        {
            // Catches: employees list was null
            // JS: like catching TypeError: Cannot read property of null
            Console.WriteLine($"List was null: {ex.Message}");
            return null;
        }
        catch (InvalidOperationException ex)
        {
            // Catches: .First() found no match (unlike FirstOrDefault which returns null)
            // JS: like array.find() returning undefined, but C# .First() THROWS
            Console.WriteLine($"Employee not found: {ex.Message}");
            return null;
        }
        catch (Exception ex)
        {
            // Catches EVERYTHING else — always put this LAST (most general)
            // JS: catch(err) catches all — C# lets you be specific first
            Console.WriteLine($"Unexpected error: {ex.Message}");
            throw; // re-throw to let caller handle (preserves stack trace)
        }
        finally
        {
            // ALWAYS runs — whether success or failure
            // JS: same as finally { } — used for cleanup
            // Use case: close file handles, database connections, etc.
            Console.WriteLine("SafeGetEmployee completed");
        }
    }

    // ═══════════════════════════════════════════════════════════════════
    // 2. VALIDATION — Guard Clauses (fail fast at method entry)
    // ═══════════════════════════════════════════════════════════════════

    // PATTERN: Check inputs FIRST, throw early if invalid
    // JS: if (!name) throw new Error("Name required") — same idea
    // WHY: Don't let bad data travel deep into your code

    public static Employee CreateEmployee(string name, string? email, decimal salary, Department department)
    {
        // ─── Guard Clauses (validate at the BOUNDARY) ───

        // .NET 6+ helper — throws ArgumentNullException with param name
        // JS: no equivalent, you write: if (!name) throw new Error(...)
        ArgumentNullException.ThrowIfNull(name, nameof(name));

        // String-specific validation
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty or whitespace.", nameof(name));

        if (name.Length > 100)
            throw new ArgumentException("Name cannot exceed 100 characters.", nameof(name));

        // Range validation
        // JS: if (salary < 0) throw new RangeError("...")
        if (salary < 0)
            throw new ArgumentOutOfRangeException(nameof(salary), "Salary cannot be negative.");

        if (salary > 1_000_000)
            throw new ArgumentOutOfRangeException(nameof(salary), "Salary exceeds maximum allowed.");

        // Email format validation (if provided)
        if (email is not null && !email.Contains('@'))
            throw new ArgumentException("Invalid email format.", nameof(email));

        // Enum validation — C# enums can hold ANY int, not just defined values!
        // JS: no equivalent problem. C#: (Department)999 is valid but meaningless
        if (!Enum.IsDefined(typeof(Department), department))
            throw new ArgumentException("Invalid department value.", nameof(department));

        // ─── All validations passed — safe to create ───
        return new Employee
        {
            Name = name,
            Email = email,
            Salary = salary,
            Department = department,
            IsActive = true,
            JoiningDate = DateTime.Now
        };
    }

    // ═══════════════════════════════════════════════════════════════════
    // 3. NULL SAFETY — Operators and patterns to avoid NullReferenceException
    // ═══════════════════════════════════════════════════════════════════

    // C# null = JS null (but C# has NO undefined!)
    // NullReferenceException = JS "Cannot read property of null/undefined"

    public static void NullSafetyExamples(Employee? employee)
    {
        // ─── 3a. Null-Conditional Operator ?. ───
        // "Call this method/property ONLY IF not null, otherwise return null"
        // JS: employee?.Name (identical syntax!)
        string? name = employee?.Name;
        string? upperName = employee?.Name?.ToUpper();

        // ─── 3b. Null-Coalescing Operator ?? ───
        // "If left side is null, use right side as fallback"
        // JS: employee?.Name ?? "Unknown" (identical!)
        string displayName = employee?.Name ?? "Unknown Employee";

        // ─── 3c. Null-Coalescing Assignment ??= ───
        // "If variable is null, assign this value"
        // JS: employee ??= new Employee() (identical!)
        string? email = null;
        email ??= "no-email@placeholder.com";

        // ─── 3d. Null-Forgiving Operator ! (use with CAUTION) ───
        // "I GUARANTEE this is not null — trust me, compiler"
        // JS: no equivalent (TypeScript has ! non-null assertion)
        // WARNING: if you're wrong, you get NullReferenceException at runtime
        // string forcedName = employee!.Name; // DANGEROUS — avoid unless certain

        // ─── 3e. Pattern Matching for null checks ───
        // Cleaner than: if (employee != null)
        if (employee is not null)
        {
            Console.WriteLine($"Employee: {employee.Name}");
        }

        if (employee is { IsActive: true, Salary: > 50000 })
        {
            // Pattern matching = check multiple properties at once
            // JS: if (employee && employee.isActive && employee.salary > 50000)
            Console.WriteLine($"{employee.Name} is active and well-paid");
        }

        // ─── 3f. is null vs == null ───
        // Prefer "is null" — it cannot be overridden by operator overloading
        if (employee is null)
        {
            Console.WriteLine("No employee provided");
        }
    }

    // ═══════════════════════════════════════════════════════════════════
    // 4. DEFENSIVE CODING — Protect against unexpected states
    // ═══════════════════════════════════════════════════════════════════

    // PRINCIPLE: "Be liberal in what you accept, strict in what you produce"
    // Don't trust external input. Validate at boundaries. Fail gracefully.

    public static decimal CalculateAverageSalary(List<Employee>? employees)
    {
        // ─── 4a. Defensive: Handle null/empty collections ───
        // JS: if (!employees?.length) return 0;
        if (employees is null || employees.Count == 0)
            return 0;

        // ─── 4b. Defensive: Filter out invalid data before processing ───
        var validSalaries = employees
            .Where(e => e is not null && e.Salary > 0)
            .Select(e => e.Salary)
            .ToList();

        if (validSalaries.Count == 0)
            return 0;

        return validSalaries.Average();
    }

    public static string GetEmployeeReport(Employee? employee)
    {
        // ─── 4c. Defensive: Early return for null ───
        if (employee is null)
            return "No employee data available.";

        // ─── 4d. Defensive: Use switch expression with exhaustive patterns ───
        // If a new Department is added, this will warn at compile time
        string deptName = employee.Department switch
        {
            Department.Engineering => "Engineering Team",
            Department.HR => "Human Resources",
            Department.Sales => "Sales Division",
            Department.Marketing => "Marketing Group",
            Department.Finance => "Finance Department",
            _ => "Unknown Department" // _ = default fallback (JS: default: in switch)
        };

        return $"{employee.Name} | {deptName} | ${employee.Salary:N0}";
    }

    // ─── 4e. TryPattern — Parse without throwing (defensive alternative) ───
    // JS: parseInt() returns NaN on failure. C#: int.Parse() THROWS.
    // TryParse = safe alternative that returns bool instead of throwing

    public static Employee? TryFindEmployee(List<Employee> employees, string? idInput)
    {
        // Instead of: int id = int.Parse(idInput);  // THROWS if invalid!
        // Use:
        if (!int.TryParse(idInput, out int id))
        {
            // idInput was null, empty, or not a number — no exception thrown!
            return null;
        }

        if (id <= 0)
            return null;

        // FirstOrDefault returns null if not found (no exception)
        return employees.FirstOrDefault(e => e.Id == id);
    }

    // ═══════════════════════════════════════════════════════════════════
    // 5. CUSTOM EXCEPTION — Create domain-specific exceptions
    // ═══════════════════════════════════════════════════════════════════

    // JS: class EmployeeNotFoundError extends Error { }
    // C#: same pattern but inherits from Exception

    public static Employee GetEmployeeOrThrow(List<Employee> employees, int id)
    {
        var employee = employees.FirstOrDefault(e => e.Id == id);

        // Throw domain-specific exception (easier to catch specifically)
        return employee ?? throw new EmployeeNotFoundException(id);
    }

    // ═══════════════════════════════════════════════════════════════════
    // 6. PUTTING IT ALL TOGETHER — Real-world method
    // ═══════════════════════════════════════════════════════════════════

    public static decimal GiveRaise(List<Employee>? employees, int employeeId, decimal raisePercent)
    {
        // VALIDATION: Guard clauses
        ArgumentNullException.ThrowIfNull(employees, nameof(employees));

        if (raisePercent <= 0 || raisePercent > 50)
            throw new ArgumentOutOfRangeException(nameof(raisePercent),
                "Raise must be between 0% and 50%.");

        // NULL SAFETY: FirstOrDefault can return null
        var employee = employees.FirstOrDefault(e => e.Id == employeeId);

        // DEFENSIVE: Check for null before using
        if (employee is null)
            throw new EmployeeNotFoundException(employeeId);

        // DEFENSIVE: Additional business rule check
        if (!employee.IsActive)
            throw new InvalidOperationException(
                $"Cannot give raise to inactive employee: {employee.Name}");

        // EXCEPTION HANDLING: Wrap risky operation
        try
        {
            decimal raiseAmount = employee.Salary * (raisePercent / 100m);
            employee.Salary += raiseAmount; // Goes through validated setter!
            return employee.Salary;
        }
        catch (ArgumentException ex)
        {
            // Salary setter might throw if result exceeds allowed range
            throw new InvalidOperationException(
                $"Raise would result in invalid salary: {ex.Message}", ex);
        }
    }
}

// ═══════════════════════════════════════════════════════════════════
// CUSTOM EXCEPTION CLASS
// ═══════════════════════════════════════════════════════════════════
// JS: class EmployeeNotFoundError extends Error {
//       constructor(id) { super(`Employee ${id} not found`); this.name = "EmployeeNotFoundError"; }
//     }

public class EmployeeNotFoundException : Exception
{
    public int EmployeeId { get; }

    public EmployeeNotFoundException(int employeeId)
        : base($"Employee with ID {employeeId} was not found.")
    {
        EmployeeId = employeeId;
    }

    // Additional constructor to chain inner exceptions
    public EmployeeNotFoundException(int employeeId, Exception innerException)
        : base($"Employee with ID {employeeId} was not found.", innerException)
    {
        EmployeeId = employeeId;
    }
}

// ═══════════════════════════════════════════════════════════════════
// QUICK REFERENCE CHEAT SHEET
// ═══════════════════════════════════════════════════════════════════
//
// ┌───────────────────┬────────────────────────────────────────────┐
// │ CONCEPT           │ KEY PATTERNS                               │
// ├───────────────────┼────────────────────────────────────────────┤
// │ Exception         │ try/catch(SpecificType)/finally            │
// │ Handling          │ throw new XxxException("message")          │
// │                   │ throw; (re-throw preserving stack)         │
// ├───────────────────┼────────────────────────────────────────────┤
// │ Validation        │ ArgumentNullException.ThrowIfNull()        │
// │                   │ Guard clauses at method start              │
// │                   │ Enum.IsDefined() for enum values           │
// │                   │ string.IsNullOrWhiteSpace()                │
// ├───────────────────┼────────────────────────────────────────────┤
// │ Null Safety       │ ?. (null-conditional)                      │
// │                   │ ?? (null-coalescing fallback)              │
// │                   │ ??= (null-coalescing assignment)           │
// │                   │ is null / is not null                      │
// │                   │ Pattern matching: is { Prop: value }       │
// ├───────────────────┼────────────────────────────────────────────┤
// │ Defensive         │ Validate inputs at boundaries              │
// │ Coding            │ TryParse over Parse                        │
// │                   │ FirstOrDefault over First                  │
// │                   │ Check collections for null/empty           │
// │                   │ switch with _ default case                 │
// │                   │ Return early for invalid states            │
// └───────────────────┴────────────────────────────────────────────┘
