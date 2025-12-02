using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha4
{
    internal class Weather
    {
        public string City { get; set; }
        public double? Temp { get; set; }

        public override string ToString()
        {
            if (Temp == null)
                return $"{City} Нет данных";
            return $"{City} {Temp}°C";
        }
    }
}
