using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week3workshop
{
    internal class numfromuserandconvetinint
    {
        public void numberconvert()
        {
            Console.WriteLine("Enter a number: ");
            string userInput = Console.ReadLine();
            try
            {
                int convertedNumber = Convert.ToInt32(userInput);
                Console.WriteLine($"The converted number is: {convertedNumber}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid number format");
            }
            finally
            {
                Console.WriteLine("Program executed");
            }
        }
    }
}
