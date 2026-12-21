using System.Collections.Generic;
using WebApp_DependencyInjection_App.Models;

namespace WebApp_DependencyInjection_App.Repositories
{

    public interface IEmployeeRepository
    {
        List<Employee> GetAll();

        Employee GetById(int id);

        void Add(Employee employee);

        void Update(Employee employee);

        void Delete(int id);
    }
}
