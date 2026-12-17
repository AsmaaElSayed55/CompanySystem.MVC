using Company.BusinessLogic.DTOs.Department;
using Company.BusinessLogic.Services.Classes;
using Company.BusinessLogic.Services.Interfaces;
using Company.Presentation.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace Company.Presentation.Controllers
{
    public class DepartmentController(IDepartmentService _departmentService, IWebHostEnvironment _env,ILogger<DepartmentController> _logger) : Controller
    {
        // Dependency Injection is Built-in for IDepartmentService and ILogger
        // BaseUrl/Department/Index
        #region Index
        [HttpGet]
        public IActionResult Index()
        {
            var departments = _departmentService.GetAllDepartments(); // return IEnumerable<Department> from the service layer
            return View(departments);
        }
        #endregion

        #region Create
        // return view[Form]
        [HttpGet]
        //public IActionResult Create()
        //{
        //    return View(); // Same Name as action[Create]
        //}

        [HttpPost]
        public IActionResult Create(CreateDepartmentDto departmentDto
            )
        {
            // modelState.IsValid is used to check if the model is valid or not, if not valid return the same view with the model to show validation errors

            // Types of key 
            // 1. property name
            // 2. string.empty --> for global error
            // nested property --> for sub property (nested type or nested property)
            //ModelState.AddModelError("Name", "Department Name is required"); // property error
            //ModelState.AddModelError("Code", "There is an error"); // property error
            //// inherited from controller base
            //ModelState.AddModelError(string.Empty, "There is an error"); // global error
            if (ModelState.IsValid) // Server side validation
            {
                // Department ==> ManagerId [Employee 1-5]
                // Attribute ManagerId [range(1-100)]
                // ManagerId ==>6
                try
                {
                    int result =_departmentService.AddDepartment(departmentDto);
                    if (result>0)
                    {
                        return RedirectToAction(nameof(Index));
                       // return View("Index",_departmentService.GetAllDepartments()); //**************
                    }
                    else
                    {
                       ModelState.AddModelError(string.Empty, "Department Can't br Created");
                    }
                    
                }
                catch(Exception ex)
                {
                    // Development --> action , log error in console , View
                    // Deployment --> action , log error in file or DB , return view (ERROR)
                    if(_env.IsDevelopment())
                    {
                        _logger.LogError($"Department can not be created because : {ex.Message} ");
                    }
                    else
                    {
                        _logger.LogError($"Department can not be created because {ex}");
                        //  return View(departmentDto);
                        return View("ErrorView",ex);

                    }
                }
                
            }
            return View(departmentDto);
        }


        #endregion

        #region Details

        [HttpGet]
        public IActionResult Details(int? id)
        {
            if (!id.HasValue)
                return BadRequest(); // 400
            var department=_departmentService.GetDepartmentById(id.Value);
            if (department == null)
                return NotFound(); // 400
            return View(department);
        }

        #endregion

        #region Edit

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (!id.HasValue)
                return BadRequest();
            var department = _departmentService.GetDepartmentById(id.Value);
            if(department == null)
                return NotFound();
            var departmmentVM = new DepartmentEditViewModel()
            {
                Code = department.Code,
                Name = department.Name,
                Description = department.Description,
                CreatedOn = department.CreatedOn.HasValue ? DateOnly.FromDateTime(department.CreatedOn.Value): default
            };

            return View(departmmentVM);
          //  return View(department);
        }

        [HttpPost]

        public IActionResult Edit([FromRoute]int? id,DepartmentEditViewModel departmentVM)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (!id.HasValue)
                        return BadRequest();
                    var updatedDeptDto = new UpdatedDepartmentDto()
                    {
                        Id=id.Value,
                        Code = departmentVM.Code,
                        Name = departmentVM.Name,
                        Description = departmentVM.Description,
                        DateOfCreation = departmentVM.CreatedOn
                    };
                    int result = _departmentService.UpdateDepartment(updatedDeptDto);
                    if (result > 0)
                    {
                        return Redirect(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Department Can't be Updated");
                    }
                }
                catch (Exception ex)
                {
                    if (_env.IsDevelopment())
                    {
                        _logger.LogError($"Department can not be created because : {ex.Message} ");
                    }
                    else
                    {
                        _logger.LogError($"Department can not be created because {ex}");
                        //  return View(departmentDto);
                        return View("ErrorView",ex); // send 

                    }
                }
            }

            return View(departmentVM);

        }

        #endregion
         
        #region Delete

        [HttpGet]
        // Get ==> render the view
        public IActionResult Delete(int? id)
        {
           if(!id.HasValue)
                return BadRequest();
            var department = _departmentService.GetDepartmentById(id.Value);
            if (department == null)
                return NotFound();
            return View(department);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            if(id==0)
                return BadRequest();
            try
            {
                bool isDeleted=_departmentService.DeletedDepartment(id);
                if(isDeleted)
                    return RedirectToAction(nameof(Index));
                else
                {
                    ModelState.AddModelError(string.Empty, "Department Can't be Deleted");
                }
            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                {
                    _logger.LogError($"Department can not be created because : {ex.Message} ");
                }
                else
                {
                    _logger.LogError($"Department can not be created because {ex}");
                    //  return View(departmentDto);
                    return View("ErrorView", ex); // send 

                }
            }
            return RedirectToAction(nameof(Delete),new {id});
        }

        #endregion
    }
}
