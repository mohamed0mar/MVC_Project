using MVC_Project.DAL.Interfaces;
using MVC_Project.DAL.Interfaces.Repositories;
using MVC_Project.DAL.Persistence.Data;
using MVC_Project.DAL.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_Project.DAL.Persistence.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            DepartmentRepository = new DepartmentRepository(context);
            _context = context;
        }

        public IDepartmentRepository DepartmentRepository { get ; set ; }

        public void Dispose()
        {
            _context.Dispose();
        }

        public int Complete()
        {
           return _context.SaveChanges();
        }
    }
}
