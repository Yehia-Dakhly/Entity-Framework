using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TPH.Enities;

namespace TPH.Contexts
{
    /*
Update-Package Microsoft.EntityFrameworkCore.Tools -Version 8.0.2
Update-Package Microsoft.EntityFrameworkCore.SqlServer -Version 8.0.2
     */
    internal class DbDataContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; }
        public DbSet<FullTimeEmployee> FullTimeEmployees { get; set; }
        public DbSet<PartTimeEmployee> PartTimeEmployees { get; set; }
        public DbDataContext() : base() { }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlServer(@"Server = JOHN; Database = TPHDatabase; Trusted_Connection = true; TrustServerCertificate = true");
        }
    }
}
