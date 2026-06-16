using EmployeeApi.Delegates;
using EmployeeApi.Models;

namespace EmployeeApi.Interfaces;



public interface IEmployeeService
{
    List<Employee> GetAll();
    Employee? GetById(int id);
    Employee Add(Employee employee);
    Employee? Update(int id, Employee employee);
    bool Delete(int id);

    
    List<object> GetRolesAndBonuses();

  
    List<Employee> Filter(Func<Employee, bool> predicate);

    
    void OnEmployeeAction(EmployeeActionHandler handler);
}
