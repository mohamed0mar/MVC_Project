using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_Project.DAL.Common.Entities;
using MVC_Project.DAL.Entities.Departments;
using MVC_Project.DAL.Persistence.Data.Configurations.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_Project.DAL.Persistence.Data.Configurations
{
    internal class DepartmentConfigurations : BaseAuditableEntityConfigurations<int, Department>
    {
        public override void Configure(EntityTypeBuilder<Department> builder)
        {
            base.Configure(builder);

            builder.Property(D => D.Code)
                .HasColumnType("nvarchar(10)") 
                .IsRequired();

            builder.Property(D => D.Name)
                .HasColumnType("nvarchar(100)")  
                .IsRequired();

            builder.Property(D => D.Description)
                .HasColumnType("nvarchar(100)"); 

        }
    }
}
