using WebApi_Error_Handling_App.Models;
using WebApi_Error_Handling_App.UnitWorkFlow;

namespace WebApi_Error_Handling_App.Service
{

    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public EmployeeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task CreateEmployeeAsync(
            Employee employee,
            Department department)
        {
            // Insert department
            await _unitOfWork.Departments.AddAsync(department);

            // Assign generated department ID after saving is not
            // necessary if you use a navigation property.
            // Here we demonstrate two independent inserts.

            await _unitOfWork.Employees.AddAsync(employee);

            // Commit both repository changes together
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<Employee>> GetEmployeesAsync()
        {
            return await _unitOfWork.Employees.GetAllAsync();
        }
    }

}

