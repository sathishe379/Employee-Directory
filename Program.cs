using EmployeeApi.Delegates;
using EmployeeApi.Interfaces;
using EmployeeApi.Models;
using EmployeeApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();



builder.Services.AddSingleton<IEmployeeService>(sp =>
{
    var service = new EmployeeService();

   
    service.OnEmployeeAction(EmployeeNotifications.LogToConsole);
    service.OnEmployeeAction(EmployeeNotifications.SendEmailNotification);
    service.OnEmployeeAction(EmployeeNotifications.AuditTrail);

    return service;
});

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



app.MapGet("/employees/roles", (IEmployeeService service) =>
    service.GetRolesAndBonuses())
    .WithName("GetRolesAndBonuses");


app.MapGet("/employees/high-salary", (IEmployeeService service) =>
    service.Filter(e => e.Salary > 80000))      
    .WithName("GetHighSalaryEmployees");

app.MapGet("/employees/department/{dept}", (Department dept, IEmployeeService service) =>
    service.Filter(e => e.Department == dept))    
    .WithName("GetByDepartment");

app.Run();
