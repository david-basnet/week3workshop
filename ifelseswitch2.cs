using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week3workshop
{
    internal class ifelseswitch2
    {
        public string daycheck()
        {
            Console.WriteLine("Enter a number (1-7): ");
            int dayNumber = int.Parse(Console.ReadLine());
            string dayName = dayNumber switch
            {
                1 => "Sunday",
                2 => "Monday",
                3 => "Tuesday",
                4 => "Wednesday",
                5 => "Thursday",
                6 => "Friday",
                7 => "Saturday",
                _ => "Invalid day number"
            };
            return dayName;
        }
    }
}
