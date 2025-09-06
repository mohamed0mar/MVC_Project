using MVC_Project.BLL.Models.DTO.Department;


namespace MVC_Project.BLL.Service.Departments
{
    public interface IDepartmentService
    {
        IEnumerable<DepartmentDTO> GetDepartments();
        DepartmentDetailsDTO? GetDepartmentById(int id);
        int CreateDepartment(CreateDepartmentDTO department);
        int UpdateDepartment(UpdateDepartmentDTO department);
        int DeleteDepartment(int id);
    }
}
