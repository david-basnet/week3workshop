using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week3workshop
{
    internal class Calculator
    {
        private int a;
        private int b;

        public Calculator()
        {
            Console.WriteLine("Enter the value for a: ");
            a = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter the value for b: ");
            b = int.Parse(Console.ReadLine());
        }

        public int Addition()
        {
            int sum = a + b;
            return sum;
        }

        public int Subtract()
        {
            int difference = a - b;
            return difference;
        }   

        public int Multiply()
        {
            int product = a * b;
            return product;
        }

        public double Division()
        {
            if (b == 0)
            {
                Console.WriteLine("Error: Division by zero is not allowed.");
                return double.NaN;
            }
            else
            { 
                double Division = (double)a / b;
                return Division;
            }
        }
    }
}
