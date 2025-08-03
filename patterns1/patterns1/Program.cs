using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//right angle trianle pattern
/*namespace patterns1
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i <=5; i++)
            {
                string a = new string('*',i);
                Console.WriteLine(a);
            }
            Console.ReadLine();
        }
    }
}*/
/*output:-
*
**
***
****
*****
     */

//reverse triangle pattern
/*namespace patterns1
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 5; i >= 1; i--)
            {
                string a = new string('*', i);
                Console.WriteLine(a);
            }
            Console.ReadLine();
        }
    }
}*/

/*output:-
*****
****
***
**
*    */


//mixed triangle pattern
/*namespace patterns1
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i <= 10; i++)
            {
                string a = new string('*', i);
                Console.WriteLine(a);
            }
            for (int i = 10-1; i >= 1; i--)
            {
                string a = new string('*', i);
                Console.WriteLine(a);
            }
            
            Console.ReadLine();
        }
    }
}*/
/*output:-
*
**
***
****
*****
******
*******
********
*********
**********
*********
********
*******
******
*****
****
***
**
*
     */


//print a number triangle
/*namespace patterns1
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <10; i++)
            {
                for (int j = 1; j <i; j++)
                {
                    Console.Write(j);
                }  
                Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}*/
/*output:-
1
12
123
1234
12345
123456
1234567
12345678*/


//

/*namespace patterns1
{
    class Program
    {
        static void Main(string[] args)
        {
            int rows = 5;

            for (int i = 1; i <= rows; i++)
            {
                // Print spaces
                string spaces = new string(' ', rows - i);

                // Print stars (2*i - 1 stars in each row)
                string stars = new string('*', i);

                // Print the full line
                Console.WriteLine(spaces + stars);
            }

            Console.ReadLine();
        }
    }
}*/
/* 
    *
   **
  ***
 ****
*****
*/

/*namespace patterns1
{
    class Program
    {
        static void Main(string[] args)
        {
            int rows = 5;

            for (int i = 1; i <= rows; i++)
            {
                // Print spaces for centering
                Console.Write(new string(' ', rows - i));

                // Print stars with space
                for (int j = 1; j < i*2; j++)
                {
                    //string a = new string('*',i);

                    //Console.Write(new string('*',i));
                    Console.Write("*");
                }

                // Move to the next line
                Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}*/
/*   
    * 
   ***
  *****
 *******
*********
*/

/*namespace patterns1
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = 0;
            int r = 5;
            for (int i = 0; i <=r; i++)
            {
                Console.Write(new string(' ', r - i));
                for (int j = 0; j < i; j++)
                {
                    Console.Write(n+i+" ");
                }
                Console.WriteLine("");
            }           
            Console.ReadLine();
        }
    }
}*/
/*
    1
   2 2
  3 3 3
 4 4 4 4
5 5 5 5 5
*/


/*namespace patterns1
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = 4;
            int R = 0;
            for (int i = 0; i <= n; i++)
            {
                Console.Write(new string(' ',n-i));

                for (int j = 0; j < i; j++)
                {
                    R = R + 1;
                    
                    Console.Write(R+" ");
                }
                Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}*/

/*
   1
  2 3
 4 5 6
7 8 9 10
*/

namespace patterns1
{
    class Program
    {
        static void Main(string[] args)
        {
            string num = Console.ReadLine();
            string reverse="";
            for (int i =num.Length-1; i >= 0; i--)
            {
                reverse=reverse+num[i];              
            }
            if (reverse == num)
            {
                Console.WriteLine("is palindrome");
            }
            else
            {
                Console.WriteLine(" no palindrome");
            }
            Console.ReadLine();
        }
    }
}