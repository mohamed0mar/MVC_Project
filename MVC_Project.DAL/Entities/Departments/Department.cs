using MVC_Project.DAL.Common;
using MVC_Project.DAL.Common.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MVC_Project.DAL.Entities.Departments
{
    public class Department:BaseAuditableEntity<int>
    {
        public /*required*/ string Name { get; set; }
        public /*required*/ string Code { get; set; }
        public string? Description { get; set; }
        [JsonConverter(typeof(DateOnlyJsonConverter))]
        public DateOnly CreationDate { get; set; }

    }
}
