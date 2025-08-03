using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1conditionalStatements
{
    public class Program
    {
        static void Main(string[] args)
        {
            /*Console.Write("enter your age = ");
            int age = Convert.ToInt32(Console.ReadLine());
            if(age<=18)
            {
                Console.WriteLine("child"); 
            }
            else if(age>=18)
            {
                if(age==18 && age<=25)
                {
                    Console.WriteLine("adult");
                }
                else if(age>25 && age<=50)
                {
                    Console.WriteLine("gentilmen");
                }
                else if(age>50 && age<=60)
                {
                    Console.WriteLine("senier citigen");

                }
                else if(age>60 && age==100)
                {
                    Console.WriteLine("old man");
                }
                else if(age>100)
                {
                    Console.WriteLine("great man");
                }
                else
                {
                    Console.WriteLine("not a human");
                }
            }
            else
            {
                Console.WriteLine("nothing ");
            }
            Console.WriteLine("bye---bye");
            Console.ReadLine();*/
            Student A = new Student();
            Console.WriteLine(A.name);
            Console.WriteLine(A.fullname);
            Console.WriteLine(A.age);
            Console.WriteLine(A.course);
            Console.ReadLine();
        }
    }
    public class Student
    {
        public string name ="subbu";
        public string fullname = "subramanyam";
        public int age = 23;
        public string course = "c#";
    }
}
