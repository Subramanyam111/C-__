using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentName
{
    public class Rectangle
    {
        public int RectangleArea(int L,int B)
        {
            return L * B;

        }
        public int RectanglePerimeter(int L,int B)
        {
            return 2 * (L + B);
        }
    }
    public class Triangle
    {
        public float TriangleArea(float b,float h)
        {
            return 0.5f* b * h;
        }
    }
             
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--RECTANGLE--");
            Rectangle R = new Rectangle();
            Console.Write("enter a length  = ");
            int L = Convert.ToInt32(Console.ReadLine());
            Console.Write("enter a length  = ");
            int B = Convert.ToInt32(Console.ReadLine());
            int res1 = R.RectangleArea(L, B);
            int res2 = R.RectanglePerimeter(L,B);
            Console.WriteLine("area of rectangle = "+res1);
            Console.WriteLine("perimeter  of rectangle = " + res2);



            Console.WriteLine("--TRIANGLE--");
            Triangle T = new Triangle();
            Console.Write("enter a base  = ");
            float b = Convert.ToSingle(Console.ReadLine());
            Console.Write("enter a hight  = ");
            float h = Convert.ToSingle(Console.ReadLine());
            float res3=T.TriangleArea(b,h);
            Console.WriteLine("area 0f trangle = "+res3);
            Console.ReadLine();
        }
    }
}
