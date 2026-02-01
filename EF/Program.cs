using Mapping.Contexts;
using Mapping.Entities;
using Mapping.Migrations;
using Microsoft.EntityFrameworkCore;

namespace Mapping
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //EnterpriseDbContext dbContext = new EnterpriseDbContext();
            /* dbContext.Employees.Add()
            // Add - Migration "Initial Create"

            // Apply Migration To Database => EF => C# Code ==> SQL Statements
            // 1. Code 
            //      dbContext.Database.Migrate(); // Apply Ups of Migrations [Not Applied]
            // 2. Package Manager Console
            //      Update-Database // Apply Ups of Migrations [Not Applied]*/


            #region Manage Resources
            //try
            //{
            //    // CRUD => Query Object Model
            //}
            //finally
            //{
            //    // Release || Free || Deallocate || Close || Dispose UnManaged Resources 
            //    dbContext.Dispose(); // Close DbConnection 
            //}

            // Syntax Suger => Try Finnaly
            //using (EnterpriseDbContext enterpriseDbContext = new())
            //{

            //} 
            #endregion

            #region Syntax Suger
            //// Syntax Suger
            //using EnterpriseDbContext enterpriseDbContext = new();
            //// CRUD => Query Object Model
            //Employee employee01 = new Employee()
            //{
            //    //EmpId = 1, // Invalid - > Has Identity
            //    EmpName = "Yehia",
            //    Age = 56,
            //    Salary = 4_000,
            //    Email = "a@gmail.com",
            //    Password = "password",
            //    PhoneNumber = "0123156",
            //    Address = "Sohag"
            //};
            //Employee employee02 = new Employee()
            //{
            //    EmpName = "Mohamed",
            //    Age = 40,
            //    Salary = 6_000,
            //    Email = "M@gmail.com",
            //    Password = "password123",
            //    PhoneNumber = "0114950",
            //    Address = "Alex"
            //}; 
            #endregion

            #region CRUD Operations
            #region Insert
            //Console.WriteLine(enterpriseDbContext.Entry(employee01).State); // Detached
            //Console.WriteLine(enterpriseDbContext.Entry(employee02).State); // Detached

            ///*// Add Locally
            ////enterpriseDbContext.Set<Employee>().Add(employee02);
            ////enterpriseDbContext.Add(employee02); // EF Core 3.1
            ////enterpriseDbContext.Entry(employee01).State = EntityState.Added;*/

            //enterpriseDbContext.Employees.Add(employee01); // Add Locallly
            //enterpriseDbContext.Employees.Add(employee02); // Add Locallly

            //Console.WriteLine(enterpriseDbContext.Entry(employee01).State); // Added
            //Console.WriteLine(enterpriseDbContext.Entry(employee02).State); // Added

            //// Add In Database
            //enterpriseDbContext.SaveChanges(); // Add Remote(DB)
            //Console.WriteLine(enterpriseDbContext.Entry(employee01).State); // Unchanged
            //Console.WriteLine(enterpriseDbContext.Entry(employee02).State); // Unchanged
            //Console.WriteLine(employee01.EmpId);
            //Console.WriteLine(employee02.EmpId);
            #endregion

            #region Retrive [Read]
            //var Employee = (from E in enterpriseDbContext.Employees
            //                where E.EmpId == 1
            //                select E).FirstOrDefault();
            //Console.WriteLine(Employee?.EmpName ?? "Not Found");

            //Console.WriteLine(Employee?.EmpId);
            #endregion

            #region Update
            //employee01.EmpName = "Dakhly";
            //Console.WriteLine(enterpriseDbContext.Entry(employee01).State);
            //var Employee = (from E in enterpriseDbContext.Employees
            //                where E.EmpId == 1
            //                select E).FirstOrDefault();

            //Console.WriteLine(enterpriseDbContext.Entry(Employee).State);
            //Employee.EmpName = "Dakhlyy"; // Locally
            //Console.WriteLine(enterpriseDbContext.Entry(Employee).State);
            //enterpriseDbContext.SaveChanges();
            //Console.WriteLine(enterpriseDbContext.Entry(Employee).State
            #endregion

            #region Remove - Delete
            //var Employee = (from E in enterpriseDbContext.Employees
            //                where E.EmpId == 2
            //                select E).FirstOrDefault();

            //Console.WriteLine(enterpriseDbContext.Entry(Employee).State);   // Unchanged
            //enterpriseDbContext.Employees.Remove(Employee);// Remove Locally
            //Console.WriteLine(enterpriseDbContext.Entry(Employee).State);   // Deleted
            //enterpriseDbContext.SaveChanges();// Remove From Database
            //Console.WriteLine(enterpriseDbContext.Entry(Employee).State);   // Detached

            #endregion
            #endregion

             
            using EnterpriseDbContext enterpriseDbContext = new EnterpriseDbContext();
            #region Loading Related Data
            #region Without Loading
            //var Employee = (from E in enterpriseDbContext.Employees
            //                where E.EmpId == 3
            //                select E).FirstOrDefault();
            //Console.WriteLine($"{Employee?.EmpName ?? "Not Found!"} :" +
            //    $": {Employee?.Department?.DeptName ?? "Not Found"}" +
            //    $" Department ID: {Employee?.DepartmentId}");
            //// By Default Navigational Property Doesn't Load

            //var Department = (from D in enterpriseDbContext.Departments
            //                  where D.DeptId == 3
            //                  select D).FirstOrDefault();
            //Console.WriteLine(Department?.DeptName ?? "No Department");

            #endregion

            #region Explicit Loading - 2 request
            // Explicit Loading - 2 request
            // 1.Get DT
            // 2.Request Related Data (One -> Reference, Many -> Collection)
            #region Employee Department
            //var Employee = (from E in enterpriseDbContext.Employees
            //                where E.EmpId == 3
            //                select E).FirstOrDefault();

            //enterpriseDbContext.Entry(Employee).Reference(E => E.Department).Load();

            //Console.WriteLine($"{Employee?.EmpName ?? "Not Found!"} :" +
            //    $": {Employee?.Department?.DeptName ?? "Not Found"}" +
            //    $" Department ID: {Employee?.DepartmentId}");
            //// By Default Navigational Property Doesn't Load

            //var Department = (from D in enterpriseDbContext.Departments
            //                  where D.DeptId == 30
            //                  select D).FirstOrDefault();
            //Console.WriteLine(Department?.DeptName ?? "No Department");
            #endregion

            #region Department Employees
            //var Department = (from D in enterpriseDbContext.Departments
            //                 where D.DeptId == 30
            //                 select D).FirstOrDefault();
            //enterpriseDbContext.Entry(Department).Collection(D => D.Employees).Load();

            //foreach (var Employee in Department?.Employees)
            //{
            //    Console.WriteLine(Employee.EmpName);
            //}
            #endregion
            #endregion

            #region Eager Loading - 1 Request - Always Load Related Data - Query Performace
            // Eager Loading - 1 Request - Always Load Related Data - Query Performace
            #region Employee Department
            //var Employee = (from E in enterpriseDbContext.Employees.Include(E => E.Department)//.Include(E => E.Test) // .ThenInclude(D => D.Test)
            //                where E.EmpId == 3
            //                select E).FirstOrDefault();

            //Console.WriteLine($"{Employee?.EmpName ?? "Not Found!"} :" +
            //    $": {Employee?.Department?.DeptName ?? "Not Found"}");
            /// By Default Navigational Property Doesn't Load


            //var Department = (from D in enterpriseDbContext.Departments.Include(D => D.Employees)
            //                  where D.DeptId == 30
            //                  select D).FirstOrDefault();
            //Console.WriteLine(Department?.DeptName ?? "No Department"); 
            #endregion

            #region Department Employees
            //var Department = (from D in enterpriseDbContext.Departments.Include(D => D.Employees)
            //                  where D.DeptId == 10
            //                  select D).FirstOrDefault();

            //foreach (var Employee in Department?.Employees)
            //{
            //    Console.WriteLine(Employee.EmpName);
            //}
            #endregion
            #endregion

            #region Lazy Loading
            // Lazy Loading
            // 1.Microsoft.EntityframeworkCore.Proxies
            // 2.optionsBuilder.UseLazyLoadingProxies().UseSqlServer()
            // 3.All All Navigational Property Must be (Public, Virtual), And All Entities Must be Public

            //var Employee = (from E in enterpriseDbContext.Employees
            //                where E.EmpId == 3
            //                select E).FirstOrDefault();
            //Console.WriteLine($"{Employee?.EmpName ?? "Not Found!"} :" +
            //    $": {Employee?.Department?.DeptName ?? "Not Found"}");
            // By Default Navigational Property Doesn't Load

            //var Department = (from D in enterpriseDbContext.Departments
            //                  where D.DeptId == 30
            //                  select D).FirstOrDefault();
            //Console.WriteLine(Department?.DeptName ?? "No Department");
            //foreach (var item in enterpriseDbContext.Employees)
            //{
            //    Console.WriteLine(item.EmpName);
            //} 
            #endregion
            #endregion


            #region Join Operator
            #region Query Expression
            //var Result = from E in enterpriseDbContext.Employees
            //             join D in enterpriseDbContext.Departments
            //             on E.DepartmentId equals D.DeptId
            //             select new
            //             {
            //                 E.EmpName,
            //                 D.DeptName
            //             };
            //var R = from E in enterpriseDbContext.Employees
            //        join D in enterpriseDbContext.Departments
            //        on E.DepartmentId equals D.DeptId
            //        where E.Salary > 5000
            //        select new { E.EmpName, D.DeptName, E.Salary }; 
            //foreach (var item in R)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Fluent Syntax
            //var result = enterpriseDbContext.Employees
            //.Join(enterpriseDbContext.Departments, E => E.DepartmentId, D => D.DeptId, (E, D) => new {E.EmpName, D.DeptName, E.Salary})
            //.Where(A => A.Salary > 3000); // if you Filter With Some Attribute you Must Select it
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #endregion


            //var Result = from i in enterpriseDbContext.EmployeeDepartmentView
            //             select i;
            //foreach (var item in enterpriseDbContext.EmployeeDepartmentView)
            //{
            //    Console.WriteLine($"{item.EmployeeName}, {item.DepartmentName}");
            //}

            #region Tracking, No Tracking
            //enterpriseDbContext.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.TrackAll; // Default
            //enterpriseDbContext.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;

            #region Tracking - As Reading
            //var Employee = (from E in enterpriseDbContext.Employees
            //               where E.EmpId == 3
            //               select E).FirstOrDefault();

            //Console.WriteLine(enterpriseDbContext.Entry(Employee).State); // UnChanged
            //Employee.EmpName = "Dakhly";
            //Console.WriteLine(enterpriseDbContext.Entry(Employee).State); // Modified
            //enterpriseDbContext.SaveChanges();
            //Console.WriteLine(enterpriseDbContext.Entry(Employee).State); // UnChanged 
            #endregion

            #region No Tracking
            //var Employee = (from E in enterpriseDbContext.Employees
            //                where E.EmpId == 3
            //                select E).AsNoTracking().FirstOrDefault();

            //Console.WriteLine(enterpriseDbContext.Entry(Employee).State); // UnChanged
            //Employee.EmpName = "Dakhly";
            //Console.WriteLine(enterpriseDbContext.Entry(Employee).State); // Modified
            //enterpriseDbContext.SaveChanges();
            //Console.WriteLine(enterpriseDbContext.Entry(Employee).State); // UnChanged 
            #endregion
            #endregion

            #region LINQ[MaxBy , MinBy]
            //Employee[] employees =
            //{
            //    new Employee() { EmpId = 1 , EmpName = "Aya" , Age = 25 , Salary = 9_000 , Email = "Aya@gmail.com" },
            //    new Employee() { EmpId = 2 , EmpName = "Omar" , Age = 30 , Salary = 6_000 , Email = "Omar@gmail.com" }
            //};

            //var MaxEmployee = employees.Max();
            //var MinEmployee = employees.Min();
            //// At least one object must implement IComparable

            ////MaxEmployee = employees.OrderByDescending(E => E.Salary).FirstOrDefault();
            ////MinEmployee = employees.OrderBy(E => E.Salary).FirstOrDefault();

            //MaxEmployee = employees.MaxBy(E => E.Salary);
            //MinEmployee = employees.MinBy(E => E.Salary);

            //Console.WriteLine($"Max = {MaxEmployee?.EmpName}");
            //Console.WriteLine($"Min = {MinEmployee?.EmpName}");
            #endregion

            /// 20250908103607_RunSqlScriptForCreatingView


        }
    }
}
