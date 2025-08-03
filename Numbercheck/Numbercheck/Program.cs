using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Numbercheck
{
    class Program
    {
        static void Main(string[] args)
        {
            //fibonacci series
            /*int a = 0;
            int b = 1;
            Console.WriteLine(a);
            Console.WriteLine(b);
            for (int i = 1;i<=7;i++)
            {               
                    int c = a + b;
                    Console.WriteLine(c);
                    a = b;
                    b = c;                       
            }*/

            // finding maximum in array
            /*int[] num = { 10, 5, 20, 4, 5, 28, 25, 45, 23 };
            int max =num[0];
            for (int i=0;i<num.Length;i++)
            {
                if (num[i] < max)
                {
                    max = num[i];
                }
            }
            Console.WriteLine(max);*/
            /*Read name, salary, and experience from the keyboard.
              - If experience is greater than 5 years,
                increase the salary by 10% and print the increased salary. 
                Otherwise, print the same salary.
            */
            /*Console.Write("enter name = ");
            string name = Console.ReadLine();
            Console.Write("enter experiance =");
            int exp = Convert.ToInt32(Console.ReadLine());
            Console.Write("enter salary ==");
            int sal = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(name);
            Console.WriteLine(exp);
            Console.WriteLine(sal);
            if (exp > 5)
            {
                float esal = (sal*0.1f)+sal;    
                Console.WriteLine("your salary is increased to 10% = "+esal);
            }
            else
            {
                Console.WriteLine("your salary is = "+sal);
            }*/

            /*Calculate the total cost with discount.
            - Ask the user to enter the quantity of items. Each item costs ₹100.
            - If total cost (quantity × 100) exceeds ₹1000, apply a 10% discount.
            - Print the final amount to be paid.
            */

            /*Console.Write("enter the quantity of items = ");
            float Q = Convert.ToSingle(Console.ReadLine())*100;
            float P = Q - (Q * 0.1f);
            if (Q > 1000)
            {
                Console.WriteLine("10% discount applyed ");
                Console.WriteLine("amount to pay = "+P);
            }
            else
            {
                Console.WriteLine("amount to pay ="+Q);
            }*/
            /*Read a character from the keyboard.
            - Check if it is uppercase or lowercase.
            Print "The entered character is uppercase.
            " or "The entered character is lowercase." accordingly.
            */
            /*Console.Write("enter a character = ");
            char c = Convert.ToChar(Console.ReadLine());
            if(c>='A' && c <= 'Z')
            {
                Console.WriteLine("upper case ");
            }
            else if(c>='a' && c <= 'z')
            {
                Console.WriteLine("lower case ");
            }
            else
            {
                Console.WriteLine("wrong input ");
            }*/

            /*for (int i = 0; i<=20;i++)
            { Console.WriteLine("Hello"); }*/


            /*fruitShop F = new fruitShop();
            int G=F.GetTotalCost("apple", 12);
            Console.Write("total cost is = "+G);
            */
            /*
            circile c = new circile();
            float c1 = c.CircileC(5);
            float c2 = c.CircileA(7);
            float c3 = c.div(5, 2);
            Console.WriteLine(c3);
            Console.WriteLine("cercomfersance of circle = "+c1);
            Console.WriteLine("area of circle = "+c2);
            Console.WriteLine($"{c1}   {c2}");
            */

            Console.ReadLine(); 
        }
    }


    /*public class fruitShop
    {
        public int GetTotalCost(string fruitName,int qty)
        {
            if (fruitName =="apple")
            {
                if(qty>10)
                {
                    return qty * 12;
                }
                else if(qty<=10)
                {
                    return qty * 15;
                }
                else
                {
                    return 0;
                }
            }
            else if (fruitName == "orange")
            {
                if (qty > 20)
                {
                    return qty * 7;
                }
                else if (qty >10&&qty<=20)
                {
                    return qty * 8;
                }
                else if (qty <= 10)
                {
                    return qty * 9;

                }
                else
                {
                    return 0;
                }
            }
            else
            {
                return 0;
            }
        }

    }*/


    /*public class circile
    {
        public float CircileC(int r)
        {
            return 2 * 3.14f * r;
        }
        public float CircileA(int r)
        {
            return 3.14f * (r * r);
        }
        public float div(float x,int y)
        {
            return x / y;
        }
    }*/
}


