using Company.BusinessLogic.DTOs.Department;
using Company.BusinessLogic.DTOs.Employee;
using Company.BusinessLogic.Services.Classes;
using Company.BusinessLogic.Services.Interfaces;
using Company.DataAccess.Models.EmployeeModule;
using Company.DataAccess.Models.Shared;
using Company.Presentation.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Company.Presentation.Controllers
{
   
    public class EmployeeController(IEmployeeService _employeeService, IWebHostEnvironment _env,ILogger<EmployeeController> _logger) : Controller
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

        [HttpPost]
        public IActionResult Create(CreateEmployeeDto employeeDto
            )
        {
            if (ModelState.IsValid)
            {
                try
                {
                    int result=_employeeService.CreateEmployee(employeeDto);
                    if (result == 0)
                    {
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Employee Can't be Created");
                    }
                }
                catch (Exception ex)
                {
                    if (_env.IsDevelopment())
                    {
                        _logger.LogError($"Employee Can't be Created because {ex.Message}");
                    }
                    else
                    {
                        _logger.LogError($"Employee Can't be Created because {ex}");
                        return View("ErrorView", ex);
                    }
                }
            }
            return View(employeeDto);
        }



        #endregion

        #region Details

        [HttpGet]
        public IActionResult Details(int? id)
        {
            if(!id.HasValue)
            {
                return BadRequest();
            }
            var employee=_employeeService.GetEmployeeById(id.Value);
                if(employee is null) return NotFound();
            return View(employee);
            
        }

        #endregion

        #region Edit

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if(!id.HasValue)
                 return BadRequest();
            var employee = _employeeService.GetEmployeeById(id.Value);
            if(employee is null) return NotFound();

            var employeeDto = new UpdateEmployeeDto()
            {
                Id = employee.Id,
                Name = employee.Name,
                Age = employee.Age,
                Address = employee.Address,
                IsActive = employee.IsActive,
                Email = employee.Email,
                Salary = employee.Salary,
                PhoneNumber = employee.PhoneNumber,
                HiringDate = employee.HiringDate,
                Gender = Enum.Parse<Gender>(employee.Gender),
                EmployeeType = Enum.Parse<EmployeeType>(employee.EmployeeType)
            };

            return View(employeeDto);
        }


        [HttpPost]
        public IActionResult Edit([FromRoute]int? id,UpdateEmployeeDto employeeDto)
        {
            if (!id.HasValue || id != employeeDto.Id)
                return BadRequest();

            if(!ModelState.IsValid) return View(employeeDto);
            try
            {
                int result=_employeeService.UpdateEmployee(employeeDto);
                if(result > 0) return RedirectToAction(nameof(Index));
                else
                {
                    ModelState.AddModelError(string.Empty,"Employee Can't be Updated");
                    return View(employeeDto);
                }
            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                {
                    _logger.LogError($"Employee Can't be Created because {ex.Message}");
                }
                else
                {
                    _logger.LogError($"Employee Can't be Created because {ex}");
                    return View("ErrorView", ex);
                }
            }
            return View(employeeDto);

        }

        #endregion

        #region Delete

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (!id.HasValue || id == 0)
                return BadRequest();
            var employee = _employeeService.GetEmployeeById(id.Value);
            if (employee == null)
                return NotFound();
            return View(employee);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            if(id==0)
                return BadRequest();
            try
            {
                bool isDeleted = _employeeService.DeleteEmployee(id);
                if (isDeleted)
                    return RedirectToAction(nameof(Index));
                else
                {
                    ModelState.AddModelError(string.Empty, "Employee Can't be Deleted");
                }
            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                {
                    _logger.LogError($"Employee can not be deleted because : {ex.Message} ");
                }
                else
                {
                    _logger.LogError($"Employee can not be deleted because {ex}");
                    return View("ErrorView", ex);  

                }
            }
            return RedirectToAction(nameof(Delete), new { id });
        }

        #endregion

    }
}
