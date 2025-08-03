using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//fibonacci series
/*namespace problem_
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 0;
            int b = 1;
            for (int i = 0; i < 10; i++)
            {
                int c = a + b;
                Console.WriteLine(c);
                a = b;
                b = c;

            }
            Console.ReadLine();
        }
    }
}*/

//factorial of a number
/*namespace problem_
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = 5;
            int num = 1;
            for (int i = n; i > 0; i--)
            {
                num = num * i;
            }
            Console.WriteLine(num);
            Console.ReadLine();
        }
    }
}*/

//finding biggest and smallest in the array 
/*namespace problem_
{
    class Program
    {
        static void Main(string[] args)
        {
            
            int[] arr = { 10, 2, 15, 16, 20, 7, 32, 51 };
            int max = arr[0];
            int min = arr[0];
            for (int i = 0; i < arr.Length; i++)
            {                   
                if (max < arr[i])
                {
                    max = arr[i];
                }
                if (min>arr[i])
                {
                    min= arr[i];
                }
            }
            Console.WriteLine("max value = "+max);
            Console.WriteLine("min value = "+min);
            Console.ReadLine();
        }
    }
}*/



/*namespace problem_
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 10, 2, 15, 16, 20, 7, 32, 51 };

            // Manual sort (bubble sort)
            for (int i = 0; i < arr.Length ; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[i] > arr[j])
                    {
                        int temp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = temp;
                    }
                }
            }

            Console.WriteLine("Array in Ascending Order:");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]);
            }

            Console.ReadLine();
        }
    }
}*/

/*namespace problem_
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 20, 200, 400, 353, 999, 1000, 3000, 1 };
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i]>=100 && nums[i]<=1000)
                {
                    Console.WriteLine(nums[i]);
                }
            }
            Console.ReadLine();            
        }
    }
}
*/

/*namespace problem_
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 5,3,2,4,6 };
            int[] num2 = new int[nums.Length];
            int a = 2;

            for (int i = 0; i < nums.Length; i++)
            {
                num2[i] = nums[i] / a;
                Console.WriteLine(num2[i]);

            }
            Console.ReadLine();
        }
    }
}*/


//finding the minimum value in the array 
/*namespace problem_
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] num = { 0, -1, 2, -2, 3, 4 };
            int max = num[0];
            for (int i = 0; i < num.Length; i++)
            {
                if (num[i]<max)
                {
                    max = num[i];
                }
            }
            Console.WriteLine(max);
            Console.ReadLine();
        }
    }
}*/



//finding secind biggest number in array 
/*namespace problem_
{
    class Program
    {
        static void Main(string[] args)

        {
            int[] num = { 2,4,3,1,20,15,13 };
            int max = num[0];
            int max1 = num[0];
            for (int i = 0; i < num.Length; i++)
            {
                if (num[i]>max)
                {
                    max1 = max;
                    max = num[i];
                
                    //Console.WriteLine(max);                  
                }
                else if (num[i] >max1 && max1!=max)
                {
                    max1 = num[i];
                }
            }            
            Console.WriteLine(max1);
            Console.ReadLine();
        }
    }
}*/


//checking prime number
/*namespace problem_
{
    class Program
    {
        static void Main(string[] args)

        {
            int n = 3;
            bool is_prime = true;
            for (int i = 2; i < n; i++)
            {
                if (n%i==0)
                {
                    is_prime = false;
                    break;
                }
            }
            if (is_prime)
            {
                Console.WriteLine("is prime");
            }
            else
            {
                Console.WriteLine("is not prime");
            }
            Console.ReadLine();
        }
    }
}*/


//printing prime numbers 
/*namespace problem_
{
    class Program
    {
        static void Main(string[] args)

        {
            int n = 100;
            int num = 0;
            for (int i = 2; i < n; i++)
            {
                bool is_prime = true;
                for (int j = 2; j < i; j++)
                {
                    if (i%j==0)
                    {
                        is_prime = false;
                        break;
                    }                   
                }
                if (is_prime)
                {
                    num = i;
                    Console.WriteLine(num);
                }
            }
            Console.ReadLine();
        }
    }
}*/

