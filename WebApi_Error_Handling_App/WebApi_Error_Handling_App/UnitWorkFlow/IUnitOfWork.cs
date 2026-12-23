using WebApi_Error_Handling_App.Models;
using WebApi_Error_Handling_App.Repositories;

namespace WebApi_Error_Handling_App.UnitWorkFlow
{
    public interface IUnitOfWork
    {
        IGenericRepository<Employee> Employees { get; }

        IGenericRepository<Department> Departments { get; }

        Task<int> SaveChangesAsync();
    }
}
