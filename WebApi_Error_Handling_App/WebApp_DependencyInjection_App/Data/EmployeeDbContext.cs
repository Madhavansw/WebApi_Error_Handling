using System.Data.Entity;
using WebApp_DependencyInjection_App.Models;

namespace WebApp_DependencyInjection_App.Data
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext()
            : base("EmployeeConnection")
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}