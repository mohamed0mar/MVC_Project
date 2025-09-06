using Microsoft.AspNetCore.Mvc;
using MVC_Project.BLL.Service.Departments;
using MVC_Project.PL.Models.Department;

namespace MVC_Project.PL.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }
        [HttpGet]
        public IActionResult Index()
        {
            var departments = _departmentService.GetDepartments();
            var departmentVM = departments.Select(d => new DepartmentViewModel
            {
                Id = d.Id,
                Name = d.Name,
                Code = d.Code,
                CreationDate = d.CreationDate
            }).ToList();

            return View(departmentVM);

        }

        
        public IActionResult Details(int? id)
        {
            if (!id.HasValue)
                return BadRequest();
            var department = _departmentService.GetDepartmentById(id.Value);
            if (department == null)
                return NotFound();
            var departmentVM = new DepartmentDetailsViewModel
            {
                Name = department.Name,
                Code = department.Code,
                Description = department.Description ?? string.Empty,
                CreationDate = department.CreationDate,
                CreatedBy = department.CreatedBy ?? string.Empty,
                CreatedOn = department.CreatedOn,
                LastModifiedBy = department.LastModifiedBy ?? string.Empty,
                LastModifiedOn = department.LastModifiedOn
            };

            return View(departmentVM);
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var delete = _departmentService.DeleteDepartment(id);
            
            return View();
        }
    }
}
