using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operators
{
    internal class Temperature
    {
        public double Celsius { get; set; }

        public Temperature(double celsius)
        {
            Celsius = celsius;
        }

        public static implicit operator Fahrenheit(Temperature t)
        {
            return new Fahrenheit(t.Celsius * 9 / 5 + 32);
        }

        public static explicit operator double(Temperature t)
        {
            return t.Celsius;   
        }


    }
}
