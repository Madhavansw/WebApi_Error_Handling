using System.Web.Mvc;
using WebApp_DependencyInjection_App.Models;
using WebApp_DependencyInjection_App.Services;

namespace WebApp_DependencyInjection_App.Controllers
{


        public class EmployeeController : Controller
        {
            private readonly IEmployeeService _service;

            // Constructor Injection
            public EmployeeController(IEmployeeService service)
            {
                _service = service;
            }
        public ActionResult Details(int id)
        {
            var employee = _service.GetEmployee(id);

            if (employee == null)
                return HttpNotFound();

            return View(employee);
        }

        public ActionResult Index()
            {
                var employees = _service.GetEmployees();

                return View(employees);
            }

            public ActionResult Create()
            {
                return View();
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public ActionResult Create(Employee employee)
            {
                if (!ModelState.IsValid)
                    return View(employee);

                _service.AddEmployee(employee);

                return RedirectToAction("Index");
            }

            public ActionResult Edit(int id)
            {
                var employee = _service.GetEmployee(id);

                if (employee == null)
                    return HttpNotFound();

                return View(employee);
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public ActionResult Edit(Employee employee)
            {
                if (!ModelState.IsValid)
                    return View(employee);

                _service.UpdateEmployee(employee);

                return RedirectToAction("Index");
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public ActionResult Delete(int id)
            {
                _service.DeleteEmployee(id);

                return RedirectToAction("Index");
            }
        }
}
    
