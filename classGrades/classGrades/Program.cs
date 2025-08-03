using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace classGrades
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("enter your marks =");
            int smarks = Convert.ToInt32(Console.ReadLine());
            if (smarks < 0 || smarks > 100)
            {
                Console.WriteLine("Invalid marks! Please enter a value between 0 and 100.");
            }
            else if (smarks>=90 && smarks<=100)
            {
                Console.WriteLine("A+");
            }
            else if (smarks >= 80 && smarks <= 89)
            {
                Console.WriteLine("A");
            }
            else if (smarks >= 70 && smarks <= 79)
            {
                Console.WriteLine("B");
            }
            else if (smarks >= 60 && smarks <= 69)
            {
                Console.WriteLine("C");
            }
            else if (smarks >= 50 && smarks <= 59)
            {
                Console.WriteLine("D");
            }
            else if (smarks >= 35 && smarks <= 49)
            {
                Console.WriteLine("E");
            }
            else
            {
                Console.WriteLine("fail");
            }
            Console.ReadLine();
        }
    }
}
