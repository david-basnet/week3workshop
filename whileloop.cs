using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week3workshop
{
    internal class whileloop
    {
        public void numberbreak()
        {
            int num = 0;
            Console.WriteLine("Numbers from 1 to 20 are: ");
             while (num <= 20)
            {
                if (num % 4 == 0)
                {
                    num++;
                    continue;
                }
                if (num == 15)
                {
                    break;
                }
                Console.WriteLine(num);
                num++;
            }
        }
    }
}
