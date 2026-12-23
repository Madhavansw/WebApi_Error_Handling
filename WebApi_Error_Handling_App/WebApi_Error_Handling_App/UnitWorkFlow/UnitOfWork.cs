using WebApi_Error_Handling_App.Data;
using WebApi_Error_Handling_App.Models;
using WebApi_Error_Handling_App.Repositories;

namespace WebApi_Error_Handling_App.UnitWorkFlow
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IGenericRepository<Employee> Employees { get; }

        public IGenericRepository<Department> Departments { get; }

        
        public UnitOfWork(AppDbContext context)
        {
            _context = context;

            Employees = new GenericRepository<Employee>(_context);

            Departments = new GenericRepository<Department>(_context);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
