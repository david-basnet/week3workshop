using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week3workshop
{
    internal class Nulloperations
    {
        public string checkoddeven()
        {
            Console.WriteLine("Enter a number to check odd or even:");
            int number = int.Parse(Console.ReadLine());

            string result = (number % 2 == 0) ? "Even" : "Odd";
            return result;
        }
    }
}
