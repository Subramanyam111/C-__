using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace temperature
{
    class Program
    {
        static void Main(string[] args)
        {

            //1.Check whether the temperature is Hot, Warm, or Cold.
            //Temp > 35 → Hot
            //Temp > 20 → Warm
            //Else → Cold
            int temp = 2;
            if(temp>35)
            {
                Console.WriteLine("hot");
            }
            else if(temp>20)
            {
                Console.WriteLine("warm");
            }
            else
            {
                Console.WriteLine("cold");
            }

            //2.Check the grade of a student based on marks:
            //If marks ≥ 75 → Distinction
            //If marks ≥ 35 → First Class
            //Else → Fail
            int s = 22;
            if (s>=75)
            {
                Console.WriteLine("distinction");
            }
            else if(s>=35)
            {
                Console.WriteLine("first class");
            }
            else
            {
                Console.WriteLine("fail");
            }
            

            //3.Check whether the number is positive, negative, or zero.
            int num = -2;
            if(num>0)
            {
                Console.WriteLine("positive number");
            }
            else if(num<0)
            {
                Console.WriteLine("negative number");
            }
            else
            {
                Console.WriteLine("zero");
            }

            //4.Check if a person is eligible to vote or not.
            int age = 2;
            if(age>=18)
            {
                Console.WriteLine("eligible");
            }
            else
            {
                Console.WriteLine("not eligible");
            }

            //5.Print "Hello" if number is greater than 0
            int a = -2;
            if (a>0)
            {
                Console.WriteLine("hello");
            }
            else
            {
                Console.WriteLine("invalid input");
            }
            Console.ReadLine();
        }
    }
}
