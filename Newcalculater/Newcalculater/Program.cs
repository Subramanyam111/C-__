using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Newcalculater
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("enter first number = ");
            float num1 = Convert.ToSingle (Console.ReadLine());
            Console.Write("enter second number = ");
            float num2 = Convert.ToSingle(Console.ReadLine());
            Console.Write("enter operator(+,-,*,/) = ");
            string O = (Console.ReadLine());
            if (O =="+")
            {
                Console.WriteLine($"Result : {num1} + {num2} = {num1+num2}");
            }
            else if (O == "-")
            {
                Console.WriteLine($"Result : {num1} - {num2} = {num1 - num2}");
            }
            else if (O == "*")
            {
                Console.WriteLine($"Result : {num1} * {num2} = {num1 * num2}");
            }
            else if (O == "/")
            {
                if (num1 == 0 || num2 == 0)
                {
                    if (num1 == 0)
                    {
                        Console.WriteLine($"Result : {num1} / {num2} = {0}");
                    }
                    else if (num2==0)
                    {
                        Console.WriteLine($"Result : {num1} / {num2} = undefined ");
                    }
                    else if (num1 == 0 && num2 == 0)
                    {
                        Console.WriteLine($"Result : {num1} / {num2} = indeterminate ");
                    }
                }
                else
                {
                    Console.WriteLine($"Result : {num1} / {num2} = {num1 / num2}");
                }
            }
            else
            {
                Console.WriteLine("invalid operater try again");
            }
            
            Console.ReadLine();
        }
    }
}
