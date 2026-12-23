using WebApi_Error_Handling_App.Service;
using Microsoft.AspNetCore.Mvc;
using WebApi_Error_Handling_App.Models;

namespace WebApi_Error_Handling_App.Controllers
{


   

    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        // Constructor Injection
        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        // GET: api/Department
        [HttpGet]
        public async Task<IActionResult> GetDepartments()
        {
            var departments = await _departmentService.GetDepartmentsAsync();

            return Ok(departments);
        }

        // POST: api/Department
        [HttpPost]
        public async Task<IActionResult> CreateDepartment(Department department)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _departmentService.CreateDepartmentAsync(department);

            return Ok("Department created successfully");
        }
    }
}
