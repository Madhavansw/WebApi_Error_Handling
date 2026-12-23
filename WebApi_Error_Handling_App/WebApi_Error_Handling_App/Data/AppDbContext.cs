using Microsoft.EntityFrameworkCore;
using WebApi_Error_Handling_App.Models;

namespace WebApi_Error_Handling_App.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Department> Departments { get; set; }
    }
}
