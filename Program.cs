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
// async + await = non-blocking (thread released during I/O)
// JS: app.get("/employees", async (req, res) => res.json(await service.getAll()))

app.MapGet("/employees", async (IEmployeeService service) =>
    await service.GetAllAsync())
    .WithName("GetAllEmployees");

app.MapGet("/employees/{id}", async (int id, IEmployeeService service) =>
{
    var employee = await service.GetByIdAsync(id);
    return employee is not null ? Results.Ok(employee) : Results.NotFound();
})
.WithName("GetEmployeeById");

app.MapPost("/employees", async (Employee employee, IEmployeeService service) =>
{
    var created = await service.AddAsync(employee);
    return Results.Created($"/employees/{created.Id}", created);
})
.WithName("CreateEmployee");

app.MapPut("/employees/{id}", async (int id, Employee employee, IEmployeeService service) =>
{
    var updated = await service.UpdateAsync(id, employee);
    return updated is not null ? Results.Ok(updated) : Results.NotFound();
})
.WithName("UpdateEmployee");

app.MapDelete("/employees/{id}", async (int id, IEmployeeService service) =>
{
    return await service.DeleteAsync(id) ? Results.NoContent() : Results.NotFound();
})
.WithName("DeleteEmployee");

// POLYMORPHISM: each employee type returns different role & bonus
app.MapGet("/employees/roles", async (IEmployeeService service) =>
    await service.GetRolesAndBonusesAsync())
    .WithName("GetRolesAndBonuses");

// DELEGATE: lambda (e => ...) is a Func<Employee, bool> passed as parameter
app.MapGet("/employees/high-salary", async (IEmployeeService service) =>
    await service.FilterAsync(e => e.Salary > 80000))
    .WithName("GetHighSalaryEmployees");

app.MapGet("/employees/department/{dept}", async (Department dept, IEmployeeService service) =>
    await service.FilterAsync(e => e.Department == dept))
    .WithName("GetByDepartment");

// ─── LINQ REPORT ENDPOINTS ───
// Each endpoint demonstrates async + LINQ techniques

app.MapGet("/reports/department-summary", async (IEmployeeReportService reports) =>
    await reports.GetDepartmentSummaryAsync())
    .WithName("GetDepartmentSummary")
    .WithTags("LINQ Reports");

app.MapGet("/reports/salary-bands", async (IEmployeeReportService reports) =>
    await reports.GetSalaryDistributionAsync())
    .WithName("GetSalaryDistribution")
    .WithTags("LINQ Reports");

app.MapGet("/reports/top-earners", async (int? count, IEmployeeReportService reports) =>
    await reports.GetTopEarnersAsync(count ?? 3))
    .WithName("GetTopEarners")
    .WithTags("LINQ Reports");

app.MapGet("/reports/search", async (string? name, Department? dept, decimal? minSalary, bool? isActive,
    IEmployeeReportService reports) =>
    await reports.SearchEmployeesAsync(name, dept, minSalary, isActive))
    .WithName("SearchEmployees")
    .WithTags("LINQ Reports");

app.MapGet("/reports/bonus", async (IEmployeeReportService reports) =>
    await reports.GetBonusReportAsync())
    .WithName("GetBonusReport")
    .WithTags("LINQ Reports");

app.MapGet("/reports/timeline", async (IEmployeeReportService reports) =>
    await reports.GetJoiningTimelineAsync())
    .WithName("GetJoiningTimeline")
    .WithTags("LINQ Reports");

app.MapGet("/reports/salary-stats", async (IEmployeeReportService reports) =>
    await reports.GetSalaryStatsAsync())
    .WithName("GetSalaryStats")
    .WithTags("LINQ Reports");

app.MapGet("/reports/paged", async (int? page, int? pageSize, IEmployeeReportService reports) =>
    await reports.GetPagedAsync(page ?? 1, pageSize ?? 3))
    .WithName("GetPaged")
    .WithTags("LINQ Reports");
    

app.Run();
