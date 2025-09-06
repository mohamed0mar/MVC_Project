using System.ComponentModel;

namespace MVC_Project.PL.Models.Department
{
    public class DepartmentViewModel
    {
        public int Id { get; set; }
        public required string Name { get; set; } 
        public required string Code { get; set; }
        [DisplayName("Creation Date")]
        public DateOnly CreationDate { get; set; }
    }
}
