using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_Project.DAL.Common.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_Project.DAL.Persistence.Data.Configurations.Common
{
    internal class BaseAuditableEntityConfigurations<TKey,TEntity>:BaseEntityConfigurations<TKey, TEntity>
        where TKey : IEquatable<TKey>
        where TEntity : BaseAuditableEntity<TKey>
    {
        public override void Configure(EntityTypeBuilder<TEntity> builder)
        {
            base.Configure(builder);

            builder.Property(B => B.CreatedBy).HasColumnType("varchar(50)");
            builder.Property(B => B.LastModifiedBy).HasColumnType("varchar(50)");
            builder.Property(B => B.LastModifiedOn).HasComputedColumnSql("GETUTCDATE()");
            builder.Property(b => b.CreatedOn)
                .HasDefaultValueSql("GETUTCDATE()");

        }
    }
}
