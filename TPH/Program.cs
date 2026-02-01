using Microsoft.EntityFrameworkCore;
using TPH.Contexts;
using TPH.Enities;

namespace TPH
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // CRUD ON TPH
            //DbDataContext dbDataContext = new DbDataContext();
            using (DbDataContext dbDataContext = new DbDataContext())
            {
                #region Create
                //FullTimeEmployee fullTimeEmployee1 = new FullTimeEmployee()
                //{
                //    Name = "Emad",
                //    Address = "Alex",
                //    Age = 14,
                //    Salary = 10000,
                //    StartDate = DateOnly.FromDateTime(DateTime.Now),
                //};
                //FullTimeEmployee fullTimeEmployee2 = new FullTimeEmployee()
                //{
                //    Name = "Abdalrahman",
                //    Address = "Cairo",
                //    Age = 19,
                //    Salary = 15216,
                //    StartDate = DateOnly.FromDateTime(DateTime.Now),
                //};
                //PartTimeEmployee partTimeEmployee1 = new PartTimeEmployee()
                //{
                //    Name = "Mostafa",
                //    Address = "Bortsiad",
                //    Age = 20,
                //    CountOfHours = 16,
                //    HoursRate = 2
                //};
                //PartTimeEmployee partTimeEmployee2 = new PartTimeEmployee()
                //{
                //    Name = "Yehia",
                //    Address = "Assuit",
                //    Age = 20,
                //    CountOfHours = 10,
                //    HoursRate = 4
                //};

                // Create
                //dbDataContext.Add(fullTimeEmployee1);
                //dbDataContext.Employees.Add(fullTimeEmployee1);
                //dbDataContext.FullTimeEmployees.Add(fullTimeEmployee1);

                //dbDataContext.Set<FullTimeEmployee>().Add(fullTimeEmployee1); // If I Don't Have DBSet
                //dbDataContext.Employees.Add(fullTimeEmployee2);
                //dbDataContext.Employees.Add(partTimeEmployee1);
                //dbDataContext.Employees.Add(partTimeEmployee2);

                //Console.WriteLine($"{dbDataContext.SaveChanges()} Rows Changed"); 
                #endregion

                //var Result = dbDataContext.Employees.ToList();
                //foreach (var item in Result)
                //{
                //    Console.WriteLine(item.Name);
                //}
                //Console.WriteLine("Part Time Employees");
                //foreach (var item in dbDataContext.Employees.OfType<PartTimeEmployee>())
                //{
                //    Console.WriteLine(item.Name);
                //}
                //Console.WriteLine("Full Time Employees");
                //foreach (var item in dbDataContext.FullTimeEmployees)
                //{
                //    Console.WriteLine(item.Name);
                //}
            }
        }
    }
}
