using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*namespace ProjectBilling
{
    class Program
    {
        static void Main(string[] args)
        {
            Billing Bill = new Billing();
            int n = Bill.GenerateBill(234);
            Console.WriteLine(n);
            Console.ReadLine();
        }
    }
}
public class Billing
{
    public int GenerateBill(int units)
    {
        int B1 = 50 * 5;
        int B2 = 100 * 7;
        int B3 = 100 * 12;
        int totalBill = 0;
        if (units<=50)
        {
            return totalBill = units * 5;
        }
        else if (units>50&&units<=150)
        {
            return totalBill = (units - 50) * 7 + B1;
        }
        else if (units>150&&units<=250)
        {
            return totalBill = (units - 150) * 12 + B1 + B2;
        }
        else
        {
            return totalBill = (units - 250) * 15 + B1 + B2 + B3;
        }
    }
}*/


//1.count digits present in number
/*namespace ProjectBilling
{
    class Program
    {
        static void Main(string[] args)
        {
            int num = 123123;
            int count = 0;
            for (; num>0;)
            {
                 num = num / 10;
                count++;
            }
            Console.WriteLine(count);
            Console.ReadLine();
        }
    }
}*/

//2.sum of all the digits present in the number
/*namespace ProjectBilling
{
    class Program
    {
        static void Main(string[] args)
        {
            int num = 123456;
            int sum = 0;
            while (num>0)
            {
                int digit = num % 10;
                sum = sum + digit;
                num = num / 10;
            }
            Console.WriteLine(sum);
            Console.ReadLine();
        }
    }
}*/

//3.print digits present in a number in each line in reverse
/*namespace ProjectBilling
{
    class Program
    {
        static void Main(string[] args)
        {
            int num = 1234;
            while (num>0)
            {
                int digit = num % 10;
                Console.WriteLine(digit);
                num = num / 10;
            }
            Console.ReadLine();
        }
    }
}*/


//verbatim string
/*namespace ProjectBilling
{
    class Program
    {
        static void Main(string[] args)
        {
            string a = @"C:\Users\admin\Desktop\study_guid\aptitude\Quantitative_aptitude";
            char[] num = new char[a.Length];

            for (int i = 0; i < a.Length; i++)
            {
                num[i] = a[i];
            }
            for (int i = num.Length-1; i >=0; i--)
            {
                //Console.Write(num[i]+"");
                if (num[i]=='a')
                {
                    num[i] = '#';

                }
                Console.Write(num[i]);
            }
            //Console.WriteLine(a.Length);
            Console.ReadLine();
        }
    }
}*/


//
/*namespace ProjectBilling
{
    class Program
    {
        static void Main(string[] args)
        {
            string x = "abcd";
            string y = "wxyz";
            string y1 = "";
            string res = "";
            for (int i = y.Length-1; i >=0; i--)
            {
                y1 = y1 + y[i];
            }
            for (int i = 0; i < x.Length; i++)
            {
                res = res + x[i];
                res = res + y1[i];
            }
            Console.WriteLine(res);
            Console.ReadLine();
        }
    }
}*/


//
/*namespace ProjectBilling
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = "karmanya vadike rasthe";
            string res = "";
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i]=='a')
                {
                    res = res + '#';

                }
                else
                {
                    res = res + s[i];
                }
            }
            Console.WriteLine(res);
            Console.ReadLine();
        }
    }
}*/


//
/*namespace ProjectBilling
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = "Learning C# is fun and powerful";
            string[] s1 = s.Split(' ');
            for (int i = s1.Length-1; i >=0; i--)
            {
                Console.Write(s1[i]+" ");
            }
            //Console.WriteLine(s);
            Console.ReadLine();
        }
    }
}*/


//
/*namespace ProjectBilling
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 12, 34, 45, 78, 1, 4, 5, 7, 92 };
            int target = 1;
            bool found = false;
            int index=0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i]==target)
                {
                    index = i;
                    found = true;
                    break;
                }               
            }
            if (found)
            {
                Console.WriteLine($"the target is in the {index}th index place");
            }
            else
            {
                Console.WriteLine("the target is not found ");
            }
            Console.ReadLine();
        }
    }
}*/

//
/*namespace ProjectBilling
{
    class Program
    {
        static void Main(string[] args)
        {
            //int[] x = { 5, 6, 4, 2, 0 };
            //string[] y = { "palle", ".net", "tech" };
            char[] z = { 'A', 'B', 'C', 'D' };
            foreach (char item in z)
            {
                Console.WriteLine(item);
            }
            Console.ReadLine();
        }
    }
}*/

//
namespace ProjectBilling
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] x = {10,1, 1, 1, 2, 3, 3, 3, 3, 1, 1, 4, 5, 6, 7, 9, 9, 5, 4,4,3 };
            HashSet<int> s = new HashSet<int>(x);
            foreach (int item in s)
            {
                Console.WriteLine(item);
            }
            Console.ReadLine();
        }
    }
}