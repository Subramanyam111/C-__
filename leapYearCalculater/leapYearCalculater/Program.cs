using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace leapYearCalculater
{
    class Program
    {
        static void Main(string[] args)
        {
            //note :- 1.the year is must be divide by 4 .
            //2.if the year divided by 4 then chech wether it divided 100 if not it is a leap year 
            //3.if it is also divided by 100 then check with 400 then if divided it is leap year if not divided not a leap year 
            Console.Write("enter a year = ");
            int Y = Convert.ToInt32(Console.ReadLine());
            if(Y%4==0)
            {
                if (Y % 100 == 0)
                {
                    if (Y % 400 == 0)
                    {
                        Console.WriteLine(Y + " is a leap year");
                    }
                    else
                    {
                        Console.WriteLine(Y + " is not a leap year");
                    }
                }
                else
                {
                    Console.WriteLine(Y + " is a leap year");
                }
            }
            else
            {
                Console.WriteLine(Y + " is not a leap year");
            }
            Console.ReadLine();
        }
    }
}
