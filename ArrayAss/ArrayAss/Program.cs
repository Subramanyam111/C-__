using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*namespace ArrayAss
{
    class Program
    {
        static void Main(string[] args)
        {
            char[] arr = { 'p', 'a', 'l', 'l', 'e', 'i' };
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] =='a'|| arr[i] == 'e' || arr[i] == 'i' || arr[i] == 'o' || arr[i] == 'u' )
                {
                    arr[i] = '@';
                }
                Console.Write(arr[i]);
            }
            
            Console.ReadLine();
        }
    }
}*/

/*namespace ArrayAss
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] arr= { 10, 11, 12, 13, 15, 14, 16, 18, 17, 19, 20 };
            //int sum = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (i % 2 == 0)
                {
                    string A = "Hii";
                    //sum = sum + arr[i];
                    //Console.WriteLine(sum);
                    //Console.Write(" " + arr[i]);
                    Console.WriteLine(A);
                }
                else
                {
                    Console.WriteLine(arr[i]);
                }
                //Console.Write(" " +arr[i]);
            }
            //Console.WriteLine(sum);
            Console.ReadLine();
        }
    }
}*/

/*namespace ArrayAss
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 10, 11, 12, 13, 15, 14, 16, 18, 17, 19, 20 };
            int sum = 0;
            //for (int i = 0; i < arr.Length; i++)
            for (int i = arr.Length-1; i > arr.Length-6; i--)
            {
                //if (arr[i]%2==0&&arr[i]%5==0)
                //{
                  //  Console.WriteLine(arr[i]);
                //}
                //if (i > 5)
                //{
                   sum = sum + arr[i];
                //}
            }
            Console.WriteLine(sum);
            Console.ReadLine();
        }
    }
}*/


/*namespace ArrayAss
{
    class Program
    {
        static void Main(string[] args)
        {
            char[] c = {'a', 'e', 'i', 'o', 'u', 'x', 'y', 'z', 'A', 'E'};
            //int num = 0;
            for (int i = 1; i < c.Length; i=i+2)
            //for (int i = c.Length-1; i >=0; i--)
            {
                Console.Write(c[i] + ",");
                //c[i] = Char.ToLower(c[i]);
                //if (c[i] == 'a' || c[i] == 'e' || c[i] == 'i' || c[i] == 'o' || c[i] == 'u')
                //if (c[i] != 'a' && c[i] != 'e' && c[i] != 'i' && c[i] != 'o' && c[i] != 'u')
                //{
                //num++;
                //Console.WriteLine("consonant");
                // Console.WriteLine("vowel");
                //c[i] = '#';
                //Console.Write(c[i] + ",");
                //}
                //else
                //{
                //   num++;
                //   c[i] = '@';
                //  Console.WriteLine(c[i]);
                //}
                //Console.Write(c[i] + ",");
            }
            //Console.WriteLine(num);
            Console.ReadLine();
        }
    }
}*/


/*namespace ArrayAss
{
    class Program
    {
        static void Main(string[] args)
        {
            char[] c = { 'a', 'e', 'i', 'o', 'u', 'x', 'y', 'z', 'A', 'E' };
            for (int i = 0; i < c.Length; i++)
            {

                if (c[i] == 'a' || c[i] == 'e' || c[i] == 'i' || c[i] == 'o' || c[i] == 'u' ||
          c[i] == 'A' || c[i] == 'E' || c[i] == 'I' || c[i] == 'O' || c[i] == 'U')
                {
                    Console.WriteLine('*');
                    //Console.WriteLine(char.ToUpper(c[i]));
                }
                else
                {
                    Console.WriteLine("&");
                   // Console.WriteLine(char.ToLower(c[i]));
                }
                //if (char.IsLower(c[i]))
                //{
                //  Console.WriteLine(c[i]);
                //}
            }
            Console.ReadLine();
        }
    }
}*/




//checking prime 
/*namespace ArrayAss
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = 7;
            bool isprime = true;
            for (int i = 2; i < n; i++)
            {
                if (n%i==0)
                {
                    isprime = false;
                    break;
                }
            }
            if (isprime)
            {
                Console.WriteLine(n+" is a prime");
            }
            Console.ReadLine();
        }
        
    }
}*/


//printing primes
namespace ArrayAss
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = 10;
            for (int i = 2; i <=n; i++)
            {
                bool isprime = true;
                for (int j = 2; j < i; j++)
                {
                    if (i%j==0)
                    {
                        isprime = false;
                        break;
                    }
                }
                if (isprime)
                {
                    Console.WriteLine(i);
                }
            }
            Console.ReadLine();
        }
    }
}