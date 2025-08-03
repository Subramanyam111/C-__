using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMI_calculater
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("enter your weight in kg : ");
            float w = Convert.ToSingle(Console.ReadLine());
            Console.Write("enter your hight in meters : ");
            float h = Convert.ToSingle(Console.ReadLine());
            float BMI = w / (h * h);
            Console.WriteLine($"your BMI is : {BMI:F2}");
            if (BMI<18.5)
            {
                Console.WriteLine("your in the under weight range");
            }
            else if (BMI >=18.5 && BMI < 25.0)
            {
                Console.WriteLine("your in the normal weight range");
            }
            else if (BMI >=25.0 && BMI<30.0)
            {
                Console.WriteLine("your in the over weight range");
            }
            else if (BMI>=30.0)
            {
                Console.WriteLine("your are obese");
            }
            Console.ReadLine();
        }
    }
}
