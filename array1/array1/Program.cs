using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace array1
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] num = new int[5] {11,12,13,14,15};
            //int num2 = 0;
            /*for(int i = 0; i < num.Length; i++)
            {
                if ( num[i] % 2 != 0)
                {
                    num2++;                   
                }
            }
            Console.WriteLine(num2);*/
            int num2 =11;
            int num3 = 0;
            for (int i = 0; i < num.Length; i++)
            {
                if (num2 == num[i])
                {
                    num3 = num[i];
                    Console.WriteLine(num[i]+" is preasent in array");
                }
                
                
            }
            if (num3!=num2)
            {
                Console.WriteLine("not found");
            }
            /*for(int i = num.Length - 1; i >=0;i--)
            {
                Console.Write(num[i]+" ");
            }*/

            Console.ReadLine();
        }
    }
}
