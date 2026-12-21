using System.Collections.Generic;
using WebApp_DependencyInjection_App.Models;

namespace WebApp_DependencyInjection_App.Services
{




   
    public interface IEmployeeService
    {
        List<Employee> GetEmployees();

        Employee GetEmployee(int id);

        void AddEmployee(Employee employee);

        void UpdateEmployee(Employee employee);

        void DeleteEmployee(int id);
    }
}