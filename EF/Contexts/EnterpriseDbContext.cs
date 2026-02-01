using Mapping.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mapping.Configurations;
//Install - Package Microsoft.Entityframeworkcore.sqlserver - v 8.0
namespace Mapping.Contexts
{
    // DbContext : Container of DB
    //              Deal With DB Through it
    //              Application Can Have More Than One DbContext

    internal class EnterpriseDbContext : DbContext
    {
        public EnterpriseDbContext():base(){ }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => 
            optionsBuilder.UseLazyLoadingProxies().UseSqlServer("Server = . ; Database = Enterprise ; Trusted_Connection = true; TrustServerCertificate=True"); // New Way
            //optionsBuilder.UseSqlServer("Data source = JOHN ; Initial Catalog = Enterprise ; Integrated Security = true "); Old Way
            // UserId = Yehia ; Password = 256100;

        public DbSet<Employee> Employees { get; set; } // Name of the Table is The Name of the Property
        //public DbSet<Department> Departments { get; set; }
        //public DbSet<Product> Products { get; set; }
        public DbSet<Projects> Projects { get; set; }
        public DbSet<Department> Departments { get; set; } // By Convention
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<EmployeeDepartmentView> EmployeeDepartmentView { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Fluent APIs
            // Fluent APIs
            //modelBuilder.Entity<Employee>()
            //    .Property(E => E.EmpName)
            //    .IsRequired(false)
            //    .HasDefaultValue("Test");
            //modelBuilder.Entity<Department>().ToTable("Departments", "dbo"); // ToView
            //modelBuilder.Entity<Department>()
            //    //.HasKey(D => D.DeptId);
            //    //.HasKey("DeptId");
            //    .HasKey(nameof(Department.DeptId));
            //modelBuilder.Entity<Department>()
            //    .Property(D => D.DeptId)
            //    .UseIdentityColumn(10, 10); // (Start, Icreament)

            //modelBuilder.Entity<Department>()
            //    .Property(D => D.DeptName)
            //    .HasColumnName("DepartmentName") // Same in Class, Updated in Database
            //    .HasColumnType("varchar")
            //    .HasMaxLength(50)
            //    .HasDefaultValue("Test")
            //    .IsRequired(false);
            ////.HasAnnotation("MaxLength", "50");
            ////
            //modelBuilder.Entity<Department>()
            //    .Property(D => D.DateOfCreation)
            //    //.HasDefaultValue(DateTime.Now); Migration XXXX
            //    .HasDefaultValueSql("GETDATE()"); // Creation 
            #endregion

            #region 3rd
            //modelBuilder.Entity<Department>(E =>
            //        {
            //            E.HasKey(nameof(Department.DeptId));
            //            E.Property(D => D.DeptId)
            //                .UseIdentityColumn(10, 10);

            //            E.Property(D => D.DeptName)
            //                .HasColumnName("DepartmentName")
            //                .HasColumnType("varchar")
            //                .HasMaxLength(50)
            //                .HasDefaultValue("Test")
            //                .IsRequired(false);
            //            E.Property(D => D.DateOfCreation)
            //                .HasDefaultValueSql("GETDATE()");
            //        }
            //    ); 
            #endregion

            modelBuilder.ApplyConfiguration(new DepartmentConfigurations());
            modelBuilder.Entity<Department>()
                .HasMany(D => D.Employees)
                .WithOne(E => E.Department)
                .HasForeignKey(E => E.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);
            //WithOne( );

            //modelBuilder.Entity<Employee>()
            //    .HasOne(E => E.Department)
            //    .WithMany(D => D.Employees);


            //modelBuilder.Entity<Student>()
            //    .HasMany(C => C.Courses)
            //    .WithMany(S => S.Students);
            // There is no Representation for Many To Many Relationship in Database

            modelBuilder.Entity<StudentCourse>()
                .HasKey(SC => new { SC.StdId, SC.CourseId });
            // Composite PK


            modelBuilder.Entity<Student>()
                .HasMany(SC => SC.StudentCourses)
                .WithOne(SC => SC.Student)
                .IsRequired(true)
                .HasForeignKey(SC => SC.StdId);

            modelBuilder.Entity<Course>()
                .HasMany(SC => SC.CourseStudents)
                .WithOne(SC => SC.Course);

            modelBuilder.Entity<EmployeeDepartmentView>().ToView("EmployeeDepartmentView").HasNoKey();
            base.OnModelCreating(modelBuilder);
        }
    }
}
