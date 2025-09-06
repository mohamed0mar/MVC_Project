using Microsoft.EntityFrameworkCore;
using MVC_Project.DAL.Entities.Departments;
using MVC_Project.DAL.Interfaces.Repositories;
using MVC_Project.DAL.Persistence.Data;

namespace MVC_Project.DAL.Persistence.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {

        private readonly AppDbContext _context;

        public DepartmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public Department? GetById(int id)
        {
            //Find = search in primary key
            var department = _context.Departments.Find(id);
            if (department != null)
                return department;
            return null;
        }
        public IEnumerable<Department> GetAll(bool withTracking = false)
        {
            return withTracking ? _context.Departments : _context.Departments.AsNoTracking();
        }

        public void Add(Department entity)
        {
            _context.Departments.Add(entity);
           
        }

        public void Delete(int id)
        {
             _context.Departments.Find(id);
        }

        public void Update(Department entity)
        {

            _context.Departments.Update(entity);
            
        }
    }
}
