using Microsoft.EntityFrameworkCore;
using MVC_Project.DAL.Entities.Departments;
using MVC_Project.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_Project.DAL.Persistence.Data.Dbintializer
{
    public class DbInitializer : IDbInitializer
    {
        private readonly AppDbContext _context;

        public DbInitializer(AppDbContext context) //Ask CLR to inject AppDbContext
        {
            _context = context; 
        }

        public void Initialize()
        {
            if (_context.Database.GetPendingMigrations().Any()) // Check for pending migrations
                _context.Database.Migrate(); // Apply migrations if any are pending
        }

        public void SeedData()
        {
            if (!_context.Departments.Any())
            {
                var departmentData =File.ReadAllText("../MVC_Project.DAL/Persistence/Data/Seeds/departments.json"); // Read JSON data from file
                var departments = System.Text.Json.JsonSerializer.Deserialize<List<Department>>(departmentData); // Deserialize JSON to list of Department objects
                if (departments != null && departments.Count > 0)
                {
                    _context.Departments.AddRange(departments); // Add departments to the context
                    _context.SaveChanges(); // Save changes to the database
                }
            }
        }
    }
}
