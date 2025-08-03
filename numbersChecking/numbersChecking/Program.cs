using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace numbersChecking
{
    class Program
    {
        static void Main(string[] args)
        {
            /* Console.Write("enter a number = ");
             int num = Convert.ToInt32(Console.ReadLine());

             int first = num / 100;
             int second = (num / 10) % 10;
             int third = num % 10;
             Console.WriteLine(first);
             Console.WriteLine(second);
             Console.WriteLine(third);
             if (num >= 100 && num <= 999)
             {
                 if (first == second || second == third || first == third)
                 {
                     if (first == second && second == third && first == third)
                     {
                         Console.WriteLine("all numbers are equal");
                     }

                     else if (first == second)
                     {
                         Console.WriteLine("first and second are equal");
                     }
                     else if (first == third)
                     {
                         Console.WriteLine("first and third are equal");
                     }
                     else
                     {
                         Console.WriteLine("second and third are equal");
                     }

                 }
                 else
                 {
                     Console.WriteLine("nothing is same ");
                 }
             }
             else
             {
                 Console.WriteLine("in valid input ,enter 3 digit number");
             }*/

            /*string a = "23";
            int b = a.Length;
            int c = Convert.ToInt32(a);
            if (c <= 1000)
            {
                Console.WriteLine();
            }*/
        
            

            Days d = new Days();
            string a=d.DayName(1);
            Console.WriteLine(a);
            Console.ReadLine();
        }
    }
    public class Days
    {
        public string DayName(int Dayno)
        {
            if (Dayno == 1)
            {
                return "monday";
            }
            else if(Dayno==2)
            {
                return "tuesday";

            }
            else
            {
                return "0";
            }
        }
    }
}
