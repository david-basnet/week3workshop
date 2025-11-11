using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week3workshop
{
    internal class returnsumofarray
    {
        public int sumofarray()
        {
            int[] numbers = { 5, 10, 15, 20, 25 };
            int total = 0;

            foreach (int number in numbers)
            {
                total += number;
            }
            return total;
        }
    }
}
