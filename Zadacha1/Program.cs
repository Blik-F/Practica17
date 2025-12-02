using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var c1 = new Color(255, 128, 0);

            var c2 = c1;

            c2.R = 132;

            Console.WriteLine("c1: " + c1); 
            Console.WriteLine("c2: " + c2);
            Console.WriteLine($"c1.R = {c1.R}, c2.R = {c2.R}");
        }
    }
}
 