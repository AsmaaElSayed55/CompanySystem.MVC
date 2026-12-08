using Company.BusinessLogic.Services.Classes;
using Company.BusinessLogic.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Company.Presentation.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _departmentService;
        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
