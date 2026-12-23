using WebApi_Error_Handling_App.Models;

namespace WebApi_Error_Handling_App.Service
{
    public interface IEmployeeService
    {
        Task CreateEmployeeAsync(Employee employee, Department department);

        Task<List<Employee>> GetEmployeesAsync();
    }

}

