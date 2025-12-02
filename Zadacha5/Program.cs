using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var emp = new Employee
            {
                Name = "Сергей",
                Dat = new DateTime(2020, 3, 15),
                Status = EmploymentStatus.Active
            };
            Console.WriteLine(emp.GetYearsWorked());
            emp.Dat = null;
            Console.WriteLine(emp.GetYearsWorked()); 
            Console.WriteLine(emp); 
        }
    }
}
