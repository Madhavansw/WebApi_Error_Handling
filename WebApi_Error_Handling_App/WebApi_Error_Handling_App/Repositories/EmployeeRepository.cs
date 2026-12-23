using Microsoft.EntityFrameworkCore;
using WebApi_Error_Handling_App.Data;
using WebApi_Error_Handling_App.Models;

namespace WebApi_Error_Handling_App.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;

        // Constructor Injection
        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        // Get all employees
        public async Task<List<Employee>> GetAllAsync()
        {
            return await _context.Employees
                .Include(e => e.Department)
                .ToListAsync();
        }

        // Get employee by ID
        public async Task<Employee> GetByIdAsync(int id)
        {
            return await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        // Add employee
        public async Task AddAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
        }

        // Update employee
        public void Update(Employee employee)
        {
            _context.Employees.Update(employee);
        }

        // Delete employee
        public void Delete(Employee employee)
        {
            _context.Employees.Remove(employee);
        }
    }
}
