using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mail16
{
    class Program
    {
        static void Main(string[] args)
        {/*16. Read a year from the keyboard.
- If the year is divisible by 400, print "leap year".
- Else if the year is divisible by 100, print "not a leap year".
- Else if the year is divisible by 4, print "leap year".
- Otherwise, print "not a leap year".
*/
            /*Console.Write("enter a year = ");
            int num = Convert.ToInt32(Console.ReadLine());
            if (num%400==0)
            {
                Console.WriteLine("leap year");
            }
            else if(num%100==0)
            {
                Console.WriteLine("not a leap year");
            }
            else if (num % 4 == 0)
            {
                Console.WriteLine("leap year");
            }
            else
            {
                Console.WriteLine("not a leap year");
            }*/

            Console.WriteLine("enter number if items = ");
            int item =( Convert.ToInt32(Console.ReadLine())*100);

            Console.WriteLine(item);
            Console.ReadLine();
        }
    }
}
