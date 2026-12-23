using WebApp_DependencyInjection_App.Models;

namespace WebApp_DependencyInjection_App.Services
{
    using System.Collections.Generic;
    using WebApp_DependencyInjection_App.Repositories;

    namespace AutofacDIWebApp.Services
    {
        public class EmployeeService : IEmployeeService
        {
            private readonly IEmployeeRepository _repository;

            public EmployeeService(IEmployeeRepository repository)
            {
                _repository = repository;
            }

            public List<Employee> GetEmployees()
            {
                return _repository.GetAll();
            }

            public Employee GetEmployee(int id)
            {
                return _repository.GetById(id);
            }

            public void AddEmployee(Employee employee)
            {
                _repository.Add(employee);
            }

            public void UpdateEmployee(Employee employee)
            {
                _repository.Update(employee);
            }

            public void DeleteEmployee(int id)
            {
                _repository.Delete(id);
            }
        }
    }
}