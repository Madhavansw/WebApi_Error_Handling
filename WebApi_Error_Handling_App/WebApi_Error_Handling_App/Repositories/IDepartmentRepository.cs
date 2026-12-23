using WebApi_Error_Handling_App.Models;

namespace WebApi_Error_Handling_App.Repositories
{
    public interface IDepartmentRepository
    {
        Task<List<Department>> GetAllAsync();

        Task<Department> GetByIdAsync(int id);

        Task AddAsync(Department department);

        void Update(Department department);

        void Delete(Department department);
    }
}
