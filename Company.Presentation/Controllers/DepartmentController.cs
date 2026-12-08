using Company.BusinessLogic.Services.Classes;
using Company.BusinessLogic.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Company.Presentation.Controllers
{
    public class DepartmentController(IDepartmentService _departmentService) : Controller
    {
        // BaseUrl/Department/Index
        public IActionResult Index()
        {
            var departments = _departmentService.GetAllDepartments(); // return IEnumerable<Department> from the service layer
            return View(departments);
        }



    }
}
