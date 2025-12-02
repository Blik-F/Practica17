using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var w1 = new Weather { City = "Москва", Temp = 22.5 };
            var w2 = new Weather { City = "Сочи", Temp = null };
            Console.WriteLine(w1); 
            Console.WriteLine(w2); 
            Console.WriteLine(w2.Temp ?? -999);
        }
    }
}
