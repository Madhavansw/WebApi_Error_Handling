using WebApi_Error_Handling_App.Models;

namespace WebApi_Error_Handling_App.Repositories
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAllAsync();

        Task<Employee> GetByIdAsync(int id);

        Task AddAsync(Employee employee);

        void Update(Employee employee);

        void Delete(Employee employee);
    }
}
