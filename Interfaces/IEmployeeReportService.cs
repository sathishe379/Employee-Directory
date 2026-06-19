using EmployeeApi.Models;

namespace EmployeeApi.Interfaces;

// LINQ Report Service — demonstrates all major LINQ operations
// Each method maps to a JS array method you already know
// All methods return Task<T> — ready for async database queries
public interface IEmployeeReportService
{
    // GroupBy + Aggregate → department-wise salary stats
    Task<List<object>> GetDepartmentSummaryAsync();

    // Custom range grouping → salary bands
    Task<List<object>> GetSalaryDistributionAsync();

    // OrderByDescending + Take → top N earners
    Task<List<object>> GetTopEarnersAsync(int count);

    // Dynamic Where chaining → flexible search
    Task<List<Employee>> SearchEmployeesAsync(string? name, Department? dept, decimal? minSalary, bool? isActive);

    // Select + polymorphic methods → bonus report
    Task<List<object>> GetBonusReportAsync();

    // OrderBy + Select → joining timeline
    Task<List<object>> GetJoiningTimelineAsync();

    // Aggregate functions → overall stats
    Task<object> GetSalaryStatsAsync();

    // Skip + Take → pagination
    Task<object> GetPagedAsync(int page, int pageSize);
}
