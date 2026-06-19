using EmployeeApi.Models;

namespace EmployeeApi.Interfaces;

// LINQ Report Service — demonstrates all major LINQ operations
// Each method maps to a JS array method you already know
public interface IEmployeeReportService
{
    // GroupBy + Aggregate → department-wise salary stats
    List<object> GetDepartmentSummary();

    // Custom range grouping → salary bands
    List<object> GetSalaryDistribution();

    // OrderByDescending + Take → top N earners
    List<object> GetTopEarners(int count);

    // Dynamic Where chaining → flexible search
    List<Employee> SearchEmployees(string? name, Department? dept, decimal? minSalary, bool? isActive);

    // Select + polymorphic methods → bonus report
    List<object> GetBonusReport();

    // OrderBy + Select → joining timeline
    List<object> GetJoiningTimeline();

    // Aggregate functions → overall stats
    object GetSalaryStats();

    // Skip + Take → pagination
    object GetPaged(int page, int pageSize);
}
