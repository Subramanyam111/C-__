using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Temperature1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("enter somthing = ");
            string S = (Console.ReadLine());
            Console.WriteLine(S.Length);
            
            /*1.Read the weather temperature from the keyboard.
            - If temperature is between 0 and 15, print "today is very cold".
            - If temperature is between 15 and 35, print "today is simple weather".
            - If temperature is between 35 and 45, print "today is very hot".
            - Otherwise, print "cannot live in this weather".
            */
            /*Console.Write("enter the temperature = ");
            int temp = Convert.ToInt32(Console.ReadLine());
            if (temp>0 && temp<=15)
            {
                Console.WriteLine("today is very cold ");
            }
            else if (temp >15 && temp <=35)
            {
                Console.WriteLine("today is simple weather");
            }
            else if (temp >35 && temp <=45)
            {
                Console.WriteLine("today is very hot");
            }
            else
            {
                Console.WriteLine("cannot live in this weather");
            }

            /* Read age from the keyboard.
             - If age is greater than 100, print "aliens".
             - If age is between 0 and 15, print "kids".
             - If age is between 15 and 60, print "young".
             - If age is between 60 and 100, print "old".*/
            /*Console.Write("enter age = ");
            int age = Convert.ToInt32(Console.ReadLine());
            if (age > 100)
            {
                Console.WriteLine("alien");
            }
            else if (age > 0 && age <= 15)
            {
                Console.WriteLine("kids");
            }
            else if (age > 15 && age <= 60)
            {
                Console.WriteLine("young");
            }
            else if (age > 60 && age <= 100)
            {
                Console.WriteLine("old");
            }*/
            
            Console.ReadLine();


        }
    }
    /*public class myclass
    {
        int a = 1;
        int b = 2;
        string c = "c";
        public long m1(int a,int b,string c)
        {
            return 1;
        }
    }*/
}
