using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_Project.BLL.Models.DTO.Department
{
    public record CreateDepartmentDTO(string Name, string Code, string? Description,DateOnly CreationDate);
}
