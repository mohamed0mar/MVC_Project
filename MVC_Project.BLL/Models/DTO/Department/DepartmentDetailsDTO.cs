using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MVC_Project.BLL.Models.DTO.Department
{
    public record DepartmentDetailsDTO(int ID, string Name, string Code, string? Description, DateOnly CreationDate, string? CreatedBy, DateTime CreatedOn, string? LastModifiedBy, DateTime LastModifiedOn);
}
