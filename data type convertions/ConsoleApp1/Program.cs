using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            //implicit 
            //1
            int A = 10;          
            long B = A;
            Console.WriteLine("implicit int to long ="+B);
            //2
            sbyte C = 20;
            int D = C;
            Console.WriteLine("implicit sbyte to int ="+D);
            Console.WriteLine("          ");

            //explicit
            //1
            int E = 30;
            sbyte F = (sbyte)E;
            Console.WriteLine("explicit int to sbyte =" + F);
            //2
            char G = '#';
            int H = (int)G;
            Console.WriteLine("explicit char to int =" + H);
            Console.WriteLine("          ");

            //convert class 
            //1
            float I = 40.23f;
            int J = Convert.ToInt32(I);
            Console.WriteLine("convert class float to int =" + J);
            //2
            int K = 150;
            char L = Convert.ToChar(K);
            Console.WriteLine("convet class int to char =" + L);
            Console.ReadLine();
        }
    }
}
