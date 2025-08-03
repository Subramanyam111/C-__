using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BigNumber
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the first number: ");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter the second number: ");
            int num2 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter the third number: ");
            int num3 = Convert.ToInt32(Console.ReadLine());

            // All three equal
            if (num1 == num2 && num2 == num3)
            {
                Console.WriteLine($"All three numbers are equal: {num1}");
            }
            // Two numbers equal and greatest
            else if (num1 == num2 && num1 > num3)
            {
                Console.WriteLine($"Two numbers are equal and greatest: {num1}");
            }
            else if (num2 == num3 && num2 > num1)
            {
                Console.WriteLine($"Two numbers are equal and greatest: {num2}");
            }
            else if (num1 == num3 && num1 > num2)
            {
                Console.WriteLine($"Two numbers are equal and greatest: {num1}");
            }
            // Two numbers equal but not greatest
            else if (num1 == num2 || num2 == num3 || num1 == num3)
            {
                Console.WriteLine("Two numbers are equal.");
                // Fall through to largest
                if (num1 >= num2 && num1 >= num3)
                {
                    Console.WriteLine($"{num1} is the greatest.");
                }
                else if (num2 >= num1 && num2 >= num3)
                {
                    Console.WriteLine($"{num2} is the greatest.");
                }
                else
                {
                    Console.WriteLine($"{num3} is the greatest.");
                }
            }
            // All numbers are different
            else
            {
                if (num1 > num2 && num1 > num3)
                {
                    Console.WriteLine($"{num1} is the greatest.");
                }
                else if (num2 > num1 && num2 > num3)
                {
                    Console.WriteLine($"{num2} is the greatest.");
                }
                else
                {
                    Console.WriteLine($"{num3} is the greatest.");
                }
            }

            Console.ReadLine();
        }
    }
}
