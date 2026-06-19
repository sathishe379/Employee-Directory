using EmployeeApi.Delegates;
using EmployeeApi.Interfaces;
using EmployeeApi.Models;
using EmployeeApi.Services;

// Program.cs = App entry point + DI setup + route definitions
// JS: like Express app setup — app.get("/route", handler)

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// ABSTRACTION: Register interface → implementation mapping
// Endpoints use IEmployeeService (interface), not EmployeeService directly
// WHY: swap to DatabaseService later by changing only this line
// AddSingleton = one shared instance for all requests
builder.Services.AddSingleton<IEmployeeService>(sp =>
{
    var service = new EmployeeService();

    // DELEGATES: subscribe 3 event handlers — all fire on create/update/delete
    service.OnEmployeeAction(EmployeeNotifications.LogToConsole);
    service.OnEmployeeAction(EmployeeNotifications.SendEmailNotification);
    service.OnEmployeeAction(EmployeeNotifications.AuditTrail);

    return service;
});

// Register LINQ report service
builder.Services.AddSingleton<IEmployeeReportService, EmployeeReportService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Employee API");
    });
}

app.UseHttpsRedirection();

// ─── ENDPOINTS ───
// DI auto-injects IEmployeeService into each handler
// JS: app.get("/employees", (req, res) => res.json(service.getAll()))

app.MapGet("/employees", (IEmployeeService service) =>
    service.GetAll())
    .WithName("GetAllEmployees");

app.MapGet("/employees/{id}", (int id, IEmployeeService service) =>
{
    var employee = service.GetById(id);
    return employee is not null ? Results.Ok(employee) : Results.NotFound();
})
.WithName("GetEmployeeById");

app.MapPost("/employees", (Employee employee, IEmployeeService service) =>
{
    var created = service.Add(employee);
    return Results.Created($"/employees/{created.Id}", created);
})
.WithName("CreateEmployee");

app.MapPut("/employees/{id}", (int id, Employee employee, IEmployeeService service) =>
{
    var updated = service.Update(id, employee);
    return updated is not null ? Results.Ok(updated) : Results.NotFound();
})
.WithName("UpdateEmployee");

app.MapDelete("/employees/{id}", (int id, IEmployeeService service) =>
{
    return service.Delete(id) ? Results.NoContent() : Results.NotFound();
})
.WithName("DeleteEmployee");

// POLYMORPHISM: each employee type returns different role & bonus
app.MapGet("/employees/roles", (IEmployeeService service) =>
    service.GetRolesAndBonuses())
    .WithName("GetRolesAndBonuses");

// DELEGATE: lambda (e => ...) is a Func<Employee, bool> passed as parameter
app.MapGet("/employees/high-salary", (IEmployeeService service) =>
    service.Filter(e => e.Salary > 80000))
    .WithName("GetHighSalaryEmployees");

app.MapGet("/employees/department/{dept}", (Department dept, IEmployeeService service) =>
    service.Filter(e => e.Department == dept))
    .WithName("GetByDepartment");

// ─── LINQ REPORT ENDPOINTS ───
// Each endpoint demonstrates a different LINQ technique
// JS equivalent noted in each comment

// LINQ: GroupBy + Aggregate → department salary stats
// JS: Object.groupBy() + reduce for stats
app.MapGet("/reports/department-summary", (IEmployeeReportService reports) =>
    reports.GetDepartmentSummary())
    .WithName("GetDepartmentSummary")
    .WithTags("LINQ Reports");

// LINQ: GroupBy with computed key → salary bands
app.MapGet("/reports/salary-bands", (IEmployeeReportService reports) =>
    reports.GetSalaryDistribution())
    .WithName("GetSalaryDistribution")
    .WithTags("LINQ Reports");

// LINQ: OrderByDescending + Take → top earners
// JS: .sort((a,b) => b.salary - a.salary).slice(0, count)
app.MapGet("/reports/top-earners", (int? count, IEmployeeReportService reports) =>
    reports.GetTopEarners(count ?? 3))
    .WithName("GetTopEarners")
    .WithTags("LINQ Reports");

// LINQ: Dynamic Where chaining → flexible search
// JS: chain .filter() calls conditionally
app.MapGet("/reports/search", (string? name, Department? dept, decimal? minSalary, bool? isActive,
    IEmployeeReportService reports) =>
    reports.SearchEmployees(name, dept, minSalary, isActive))
    .WithName("SearchEmployees")
    .WithTags("LINQ Reports");

// LINQ: Select + polymorphism → bonus report
// JS: .filter().sort().map() chain
app.MapGet("/reports/bonus", (IEmployeeReportService reports) =>
    reports.GetBonusReport())
    .WithName("GetBonusReport")
    .WithTags("LINQ Reports");

// LINQ: OrderBy + ThenBy → multi-column sort
// JS: complex .sort() comparator
app.MapGet("/reports/timeline", (IEmployeeReportService reports) =>
    reports.GetJoiningTimeline())
    .WithName("GetJoiningTimeline")
    .WithTags("LINQ Reports");

// LINQ: Sum, Average, Min, Max, Count, Any, All → aggregate stats
// JS: multiple .reduce() calls
app.MapGet("/reports/salary-stats", (IEmployeeReportService reports) =>
    reports.GetSalaryStats())
    .WithName("GetSalaryStats")
    .WithTags("LINQ Reports");

// LINQ: Skip + Take → pagination
// JS: .slice((page-1)*size, page*size)
app.MapGet("/reports/paged", (int? page, int? pageSize, IEmployeeReportService reports) =>
    reports.GetPaged(page ?? 1, pageSize ?? 3))
    .WithName("GetPaged")
    .WithTags("LINQ Reports");

app.Run();
