using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week3workshop
{
    internal class ifelseswitch
    {
        public string agecheck()
        {
            Console.WriteLine("Enter your age:");
            int age = int.Parse(Console.ReadLine());

            if (age < 0)
            {
                return "Invalid age";
            }
            else if (age < 13)
            {
                return "Child";
            }
            else if (age >= 13 && age<20) 
            {
                return "Teenager";
            }
            else if (age >= 20)
            {
                return "Adult";
            }
            return "";
        }
    }
}
