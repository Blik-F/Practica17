using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha5
{
    public enum EmploymentStatus
    {
        Active,
        OnLeave,
        Terminated
    }

    public class Employee
    {
        public string Name { get; set; }
        public DateTime? Dat { get; set; }
        public EmploymentStatus Status { get; set; }

        public int GetYearsWorked()
        {
            if (!Dat.HasValue)
                return -1;
            return DateTime.Now.Year - Dat.Value.Year;
        }

        public override string ToString()
        {
            string op = Dat.HasValue ? $"{GetYearsWorked()}" : "не указан";
            return $"{Name}, статус {Status}, стаж {op}";
        }
    }
}