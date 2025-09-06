using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_Project.BLL.Models.DTO.Department
{
    public record DepartmentDTO(int Id, string Name, string Code, DateOnly CreationDate);
}
