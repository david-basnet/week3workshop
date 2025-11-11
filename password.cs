using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week3workshop
{
    internal class password
    {
        public string Passwordcheck()
        {
            Console.WriteLine("Enter your password:");
            string password = Console.ReadLine();

            try
            {
                if (string.IsNullOrEmpty(password))
                {
                    throw new ArgumentException("Password cannot be empty.");
                }
                if (password.Length < 8)
                {
                    throw new ArgumentException("Password must be at least 6 characters long.");
                }
                
                return "Password satisfied the requirement.";
            }
            catch (ArgumentException ex)
            {
                return ex.Message;
            }
        }
    }
}
