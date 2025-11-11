using System.Security.AccessControl;

namespace week3workshop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator calculator = new Calculator();
            Nulloperations nulloperations = new Nulloperations();
            ifelseswitch ifelseswitch = new ifelseswitch();
            ifelseswitch2 ifelseswitch2 = new ifelseswitch2();
            forloop forloop = new forloop();
            whileloop whileloop = new whileloop();
            returnsumofarray returnsumofarray = new returnsumofarray();
            numfromuserandconvetinint numfromuserandconvetinint = new numfromuserandconvetinint();
            password password = new password();

            Console.WriteLine("Addition :" + calculator.Addition());
            Console.WriteLine("Subtraction :" + calculator.Subtract());
            Console.WriteLine("Multiplication :" + calculator.Multiply());
            Console.WriteLine("Division :" + calculator.Division());
            Console.WriteLine("The number is :" + nulloperations.checkoddeven());
            Console.WriteLine("Age Category:" + ifelseswitch.agecheck());
            Console.WriteLine("Day of the week:" + ifelseswitch2.daycheck());
            Console.WriteLine("Nth term of the series is :" + forloop.nthterm());
            whileloop.numberbreak();
            Console.WriteLine("Sum of array elements is :" + returnsumofarray.sumofarray());
            numfromuserandconvetinint.numberconvert();
            Console.WriteLine("Password Strength:" + password.Passwordcheck());
        }
    }
}
