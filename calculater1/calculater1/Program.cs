using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculater1
{
    class Program
    {
        static void Main(string[] args)
        {
            /*Cal c = new Cal();
            Console.Write("enter value of a = ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.Write("enter value of b = ");
            int b = Convert.ToInt32(Console.ReadLine());
            int res = c.Calculater(a, b);
            Console.WriteLine("sum = "+res);
            Console.ReadLine();*/
            Console.WriteLine("-----calculater-----");
            Console.WriteLine("````````````````````");
            Console.Write("enter value of a = ");
            decimal a = Convert.ToInt32(Console.ReadLine());
            Console.Write("enter value of b = ");
            decimal b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("--select any arithmaetic oprater--");
            Console.Write("enter the opertaion = ");
            string c = Console.ReadLine();
            Console.WriteLine("///////////////////");
            if (c == "+" || c == "add")
            {
                Console.WriteLine("----addition----");
                Console.WriteLine("      "+a + "+" + b + "=" + (a + b));
   
           
            }
            else if(c == "-" || c == "sub")
            {
                Console.WriteLine("----subtraction----");
                Console.WriteLine("      "+a + "-" + b + "=" + (a - b));
            }
            else if (c == "*" || c == "mul")
            {
                Console.WriteLine("----multiplication----");
                Console.WriteLine("      "+a + "*" + b + "=" + (a * b));
            }
            else if (c == "/" || c == "dev")
            {
                Console.WriteLine("----devision----");
                Console.WriteLine("      "+a + "/" + b + "=" + (a / b));
            }
            else if (c == "%" || c == "rem")
            {
                Console.WriteLine("----remainder----");
                Console.WriteLine("      "+a + "%" + b + "=" + (a % b));
            }
            else
            {
                Console.WriteLine("invalid input");
            }
            Console.WriteLine("////////////////");
            Console.WriteLine("----bye__bye----");
            Console.WriteLine("################");
            Console.ReadLine();
        }
    }
    /*public class Cal
    {
        public int Calculater(int a,int b)
        {
            int res1 = a + b;
            return res1;
        }

    }*/
}
