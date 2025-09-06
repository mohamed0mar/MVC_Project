namespace MVC_Project.BLL.Models.DTO.Department
{
    public record UpdateDepartmentDTO(int ID, string Name, string Code, string? Description,DateOnly CreationDate);
}