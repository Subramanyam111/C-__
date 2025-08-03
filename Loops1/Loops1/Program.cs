using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//1.length of a string 
/*namespace Loops1
{
    class Program
    {
        static void Main(string[] args)

        {
            string a = "subramanyam";
            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine(a[i]);
                //Console.ReadLine();
            }
            Console.ReadLine();
        }
    }
}
*/

//2.printing even numbers in an array 
/*namespace Loops1
{
    class Program
    {
        static void Main(string[] args)

        {
            int[] a = { 1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20} ;
            Console.WriteLine("even");

            for (int i = 0; i <a.Length; i++)
            {

                if (a[i] % 2 == 0)
                {
                   int  b =a[i];
                   Console.WriteLine(b);
                }
                
            }
            Console.ReadLine();
        }
    }
}*/

//3.sum of 1-100 
/*namespace Loops1
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 0;
            for (int i = 0; i <= 100; i++)
            {
                a = a+i;
                //Console.WriteLine(a);
            }
            Console.WriteLine(a);
            Console.ReadLine();
        }
    }
}*/

//4.Print the multiplication tables if 1 to (up to 10).
/*namespace Loops1
{
    class Program
    {
        static void Main(string[] args)

        {
            for (int i = 1; i <=10; i++)
            {
               int T1 = 1 * i;
                Console.Write("1"+"X"+i+"="+T1+"  ");
                int T2 = 2 * i;
                Console.Write("2" + "X" + i + "=" + T2 + "  ");
                int T3 = 3 * i;
                Console.Write("3" + "X" + i + "=" + T3 + "  ");
                int T4 = 4 * i;
                Console.Write("4" + "X" + i + "=" + T4 + "  ");
                int T5 = 5 * i;
                Console.Write("5" + "X" + i + "=" + T5 + "  ");
                int T6 = 6 * i;
                Console.Write("6" + "X" + i + "=" + T6 + "  ");
                int T7 = 7 * i;
                Console.Write("7" + "X" + i + "=" + T7 + "  ");
                int T8 = 8 * i;
                Console.Write("8" + "X" + i + "=" + T8 + "  ");
                int T9 = 9 * i;
                Console.Write("9" + "X" + i + "=" + T9 + "  ");
                int T10 = 10 * i;
                Console.WriteLine("10" + "X" + i + "=" + T10 + "  ");
            }
            Console.ReadLine();
        }
    }
}*/

//5.Print numbers from 10 to 1 in reverse.
/*namespace Loops1
{
    class Program
    {
        static void Main(string[] args)

        {
            for (int i = 10; i > 0; i--)
            {
                Console.WriteLine(i);
            }
            Console.ReadLine();
        }
    }
}*/

//6.finding the max value in array
/*namespace Loops1
{
class Program
{
    static void Main(string[] args)

    {
        int[] a = { 1,2,3,4,5,6,7,8,9,10,23,11,12,13,14,15,16,17,18,19,20} ;
          int max = a[0];
        for (int i = 0; i <a.Length; i++)
        {
                if (max < a[i])
                     max = a[i];

        }
            Console.WriteLine(max);
        Console.ReadLine();
    }
}
}*/

//7.Print the square of numbers from 1 to 10.
/*namespace Loops1
{
    class Program
    {
        static void Main(string[] args)

        {
            for (int i = 1; i <=10; i++)
            {
                Console.WriteLine(i*i);
            }
            Console.ReadLine();
        }
    }
}*/

//8.Print only odd numbers from 1 to 50.
/*namespace Loops1
{
    class Program
    {
        static void Main(string[] args)

        {
        
    for (int i = 0; i <=50; i++)
            {
                if(i%2!=0)
                    Console.WriteLine(i);
            }
            Console.ReadLine();
        }

    }
}*/

//9.Print all alphabets from A to Z.
/*namespace Loops1
{
    class Program
    {
        static void Main(string[] args)

        {
            for (char i = 'A'; i <='Z'; i++)
            {
                Console.Write(i);//to print ditectly the given formate of characters 
                //Console.WriteLine(char.ToLower(i));//to convert upper case to lower case 
                //Console.WriteLine(char.ToUpper(i));//to convert lower case to upper case
            }
            Console.ReadLine();
        }
    }
}*/

//10.Calculate factorial of a given number n.
/*namespace Loops1
{
    class Program
    {
        static void Main(string[] args)

        {
            int a = 5;
            for (int i = a; i >1; i--)
            {
                a = a * (i-1);
            }            
            Console.WriteLine(a);
            Console.ReadLine();
        }
    }
}*/

//11.Find the sum of even numbers between 1 to 50.
/*namespace Loops1
{
    class Program
    {
        static void Main(string[] args)

        {
            Console.Write("enter a even sum limit no : ");
            int a=Convert.ToInt32(Console.ReadLine());
            //int a = 50;
            int b = 0;
            int c = 0;
            for (int i = 1; i <=a; i++)
            {
                if (i % 2 == 0)
                {
                    b = b + i;//adding even numbers 
                    c = c+1;//adding the number of even numbers in between
                    
                }
                
                //Console.WriteLine(b);
            }
            Console.WriteLine("the number of even numbers up to "+a+" : "+c);
            Console.WriteLine("sum of even numbers "+b);
            Console.ReadLine();
        }
    }
}*/


//printing palindrem
/*namespace Loops1
{
    class Program
    {
        static void Main(string[] args)

        {
            int num1 = 1;
            int num = 3;            
            for (int i= num1;i  <=num; i++)
            {
                Console.Write(i);
                if (i == num)
                {
                    for (int j = num-1; j >=num1; j--)
                    {
                        Console.Write(j);
                    }
                }
            }
            Console.ReadLine();
        }
    }
}*/

// checking palindrem
/*namespace Loops1
{
    class Program
    {
        static void Main(string[] args)

        {
            int num = 121;
            int original = num;
            int reversed = 0;

            while (num > 0)
            {
                int digit = num % 10;
                reversed = reversed * 10 + digit;
                num =num/10;
            }

            if (original == reversed)
            {
                Console.WriteLine("Palindrome");
            }
            else
            {
                Console.WriteLine("Not a Palindrome");
            }
            Console.ReadLine();
        }
    }
}*/

//checking prime number or not 
/*namespace Loops1
{
    class Program
    {
        static void Main(string[] args)

        {
            int num = 3;
            bool prime = true;
            for (int i = 2; i < num; i++)
            {
                if (num % i == 0)
                {
                    prime = false;
                }
                
            }
            if (prime)
            {
                Console.WriteLine("prime");
            }
            else
            {
                Console.WriteLine("not prime");
            }
            Console.ReadLine();
        }
    }
}*/


//fibonacci series 
/*namespace Loops1
{
    class Program
    {
        static void Main(string[] args)

        {
            int A = 0;
            int B = 1;
            for (int i = 0; i < 45; i++)
            {
                int C = A + B;
                if(C<=10)
                Console.WriteLine(C);

                A = B;
                B = C;
            }
            Console.ReadLine();
        }
    }
}*/

// factorial of a number 
/*namespace Loops1
{
    class Program
    {
        static void Main(string[] args)

        {
            int A = 1;
            int n = 10;
            for (int i = 1; i <= n; i++)
            {
                 A = A * i;
               // Console.WriteLine(A+"*"+i+" = "+A);
            }
            Console.WriteLine(A);

            Console.ReadLine();
        }
    }
}*/

namespace Loops1
{
    class Program
    {
        static void Main(string[] args)

        {
            int A = 5;
            for (int i = 1; i<=A; i++)
            {
                for (int j = 1; j <=A+i-1; j++)
                {
                    if(j<=A-i)
                   Console.Write(" ");
                    else
                    Console.Write("*");
                    
                }
                
                Console.WriteLine();
            }
            //Console.WriteLine();
            Console.ReadLine();
        }
    }
}

