using WebApi_Error_Handling_App.Models;
using WebApi_Error_Handling_App.UnitWorkFlow;

namespace WebApi_Error_Handling_App.Service
{

    public class DepartmentService : IDepartmentService
    {
        private readonly IUnitOfWork _unitOfWork;

        // Constructor Injection
        public DepartmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task CreateDepartmentAsync(Department department)
        {
            await _unitOfWork.Departments.AddAsync(department);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<Department>> GetDepartmentsAsync()
        {
            return await _unitOfWork.Departments.GetAllAsync();
        }
    }
}

