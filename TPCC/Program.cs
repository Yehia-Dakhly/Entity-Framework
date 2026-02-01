using TPCC.Contexts;
using TPCC.Entities;

namespace TPCC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using CompanyDbContext companyDbContext = new CompanyDbContext();
            FullTimeEmployee fullTimeEmployee01 = new FullTimeEmployee()
            {
                Name = "Yehia",
                Address = "Alex",
                Salary = 400000,
                StartDate = DateTime.Now,
                Age = 16
            };
            PartTimeEmployee partTimeEmployee01 = new PartTimeEmployee()
            {
                Name = "Emad",
                Address = "Shoag",
                CountOfHours = 40,
                HourRate = 1.5M,
                Age =  21
            };

            //companyDbContext.FullTimeEmployees.Add(fullTimeEmployee01);
            //companyDbContext.PartTimeEmployees.Add(partTimeEmployee01);
            ///// Added Locally
            //companyDbContext.SaveChanges(); // Added Remotely (Database)

            var Employes = from PTE in companyDbContext.Employees
                             select PTE;
            //var FTEmployes = from FTE in companyDbContext.Employees
            //                 select FTE;

            foreach (var item in Employes.OfType<PartTimeEmployee>())
            {
                Console.WriteLine($"PTE: {item.Id}, {item.Name}, {item.CountOfHours}, {item.HourRate}");
            }
            foreach (var item in Employes.OfType<FullTimeEmployee>())
            {
                Console.WriteLine($"FTE: {item.Id}, {item.Name}, {item.StartDate}, {item.Salary}");

            }
        }
    }
}
