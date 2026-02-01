using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPH.Enities
{
    internal class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
    }
    class FullTimeEmployee : Employee
    {
        public int Salary { get; set; }
        public DateOnly StartDate { get; set; }
    }
    class PartTimeEmployee : Employee
    {
        public int CountOfHours { get; set; }
        public int HoursRate { get; set; }
    }
}
