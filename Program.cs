using EmployeeApi.Interfaces;
using EmployeeApi.Models;
using EmployeeApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

//   IEmployeeService, give EmployeeService" =====
// This is called Dependency Injection (DI)
// Singleton = one shared instance for the entire app
builder.Services.AddSingleton<IEmployeeService, EmployeeService>();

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


// GET all employees
app.MapGet("/employees", (IEmployeeService service) =>
    service.GetAll())
    .WithName("GetAllEmployees");

// GET employee by id
app.MapGet("/employees/{id}", (int id, IEmployeeService service) =>
{
    var employee = service.GetById(id);
    return employee is not null ? Results.Ok(employee) : Results.NotFound();
})
.WithName("GetEmployeeById");

// POST create new employee
app.MapPost("/employees", (Employee employee, IEmployeeService service) =>
{
    var created = service.Add(employee);
    return Results.Created($"/employees/{created.Id}", created);
})
.WithName("CreateEmployee");

// PUT update employee
app.MapPut("/employees/{id}", (int id, Employee employee, IEmployeeService service) =>
{
    var updated = service.Update(id, employee);
    return updated is not null ? Results.Ok(updated) : Results.NotFound();
})
.WithName("UpdateEmployee");

// DELETE employee
app.MapDelete("/employees/{id}", (int id, IEmployeeService service) =>
{
    return service.Delete(id) ? Results.NoContent() : Results.NotFound();
})
.WithName("DeleteEmployee");

app.Run();
