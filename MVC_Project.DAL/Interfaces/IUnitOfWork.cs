using MVC_Project.DAL.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_Project.DAL.Interfaces
{
    public interface IUnitOfWork
    {
        //Unit of work Is Represent The DbContext Calss
        //DbContext Class Have DbSet Properties For Each Entity = Unit of Work Contains All Repositories
        //DbContext Class Have SaveChanges Method = Unit of Work Have Complete Method
        //DbContext Class Have Dispose Method = Unit of Work Have Dispose Method
        //Unit of work contains all repositories in the project
        public IDepartmentRepository DepartmentRepository { get; set; }
        void Dispose();
        int Complete();
    }
}
