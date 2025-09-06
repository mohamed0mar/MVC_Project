using MVC_Project.DAL.Entities.Departments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_Project.DAL.Interfaces.Repositories
{
    public interface IDepartmentRepository
    {
        IEnumerable<Department> GetAll(bool withTracking = false);
        Department? GetById(int id);
        void Add(Department entity);
        void Update(Department entity);
        void Delete(int id);
    }
}
