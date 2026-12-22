using Company.BusinessLogic.DTOs.Department;
using Company.BusinessLogic.DTOs.Employee;
using Company.BusinessLogic.Services.Classes;
using Company.BusinessLogic.Services.Interfaces;
using Company.Presentation.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Company.Presentation.Controllers
{
   
    public class EmployeeController(IEmployeeService _employeeService) : Controller
    {
       // BaseUrl/Employee/Index ==> Send Data from Controller ==> View
        #region Index
        [HttpGet]
        public IActionResult Index()
        {
            var Employees = _employeeService.GetAllEmployees();  
            return View(Employees);
        }
        #endregion

        #region Create

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        //[HttpPost]
        //public IActionResult Create(CreateEmployeeDto employeeDto
        //    )
        //{

        //}



        #endregion

        #region Details

        [HttpGet]
        public IActionResult Details(int? id)
        {
            return View();
        }

        #endregion

        #region Edit

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            return View();
        }

        //   [HttpPost]

        //public IActionResult Edit([FromRoute] int? id, DepartmentEditViewModel departmentVM)
        //{


        //}

        #endregion

        #region Delete

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            return View();
        }

        #endregion

    }
}
