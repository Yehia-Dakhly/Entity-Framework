using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TPCC.Entities;

namespace TPCC.Contexts
{
    internal class CompanyDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = JOHN; Database = NewCompany; Trusted_Connection = true; TrustServerCertificate = true");
        }
        //public DbSet<PartTimeEmployee> PartTimeEmployees { get; set; }
        //public DbSet<FullTimeEmployee> FullTimeEmployees { get; set; }
        public DbSet<Employee> Employees { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Fluent APIs
            // TPH
            modelBuilder.Entity<FullTimeEmployee>()
                .HasBaseType<Employee>();
            modelBuilder.Entity<PartTimeEmployee>()
                .HasBaseType<Employee>();
            //TPH => Map FullTime & PartTime Employee To One Table Employee
            // Add New Column Nvarchar Named Disciminator [FullTime || PartTime]
            base.OnModelCreating(modelBuilder);
        }
    }
}
