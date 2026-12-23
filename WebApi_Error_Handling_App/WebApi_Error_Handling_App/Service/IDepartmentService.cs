using WebApi_Error_Handling_App.Models;

namespace WebApi_Error_Handling_App.Service
{
    public interface IDepartmentService
    {
        Task CreateDepartmentAsync(Department department);

        Task<List<Department>> GetDepartmentsAsync();
    }

}

