using Mapping.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mapping.Configurations
{
    internal class DepartmentConfigurations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(nameof(Department.DeptId));
            builder.Property(D => D.DeptId)
                .UseIdentityColumn(10, 10);

            builder.Property(D => D.DeptName)
                .HasColumnName("DepartmentName")
                .HasColumnType("varchar")
                .HasMaxLength(50)
                .HasDefaultValue("Test")
                .IsRequired(false);
            builder.Property(D => D.DateOfCreation).HasDefaultValueSql("GETDATE()");
        }
    }
}
