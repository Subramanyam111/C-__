using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*namespace SwitchTest
{
    /*public class student
    {
        public string GetGeade(float a,int b,int c,int d,int e)
        {
            float Total = a + b + c + d + e;
            float per = (Total / 500) * 100;
            if (per >=0 && per<=100)
            {
                if(per >= 90)
                {
                    return "grade A";
                }
                else if (per >= 80)
                {
                    return "grade B";
                }
                else if (per >= 70)
                {
                    return "grade C";
                }
                else if (per >= 60)
                {
                    return "grade D";
                }
                else if (per >= 40)
                {
                    return "grade E";
                }
                else if (per <= 40)
                {
                    return "grade F";
                }
            }            
            return "invalid";
        }
    }*/
/*class Program
{
    static void Main(string[] args)
    {
        /*student s = new student();
        string Grade=s.GetGeade(50f, 54, 87, 68, 42);
        Console.WriteLine(Grade);
        Console.ReadLine();*/


/*Grade g = new Grade();
char c = 'b';
c=char.ToUpper(c);
g.Sgrade(c);*/
//BankAccount B = new BankAccount();
//B.Withdraw(2000);

//       }
//    }

/*3. Bank Account Class with Withdraw Method
Create a class `BankAccount` with fields: `balance` (double).
Create a method `Withdraw(double amount)` that:
- Checks if the `amount` is less than or equal to `balance`.
- If yes, reduce `balance` by `amount` and print "Withdrawal successful. Remaining balance: X".
- If no, print "Insufficient balance".
*/

/*public class BankAccount
{
    public void Withdraw(double amount)
    {
        double balance = 10000;
        if (amount <= balance)
        {
            double X = balance - amount;
            Console.WriteLine(amount +" : withDrawal successfull .Remaining balance : "+X);
        }
        else
        {
            Console.WriteLine("insufficent balance");
        }
        Console.ReadLine();
    }

}

/* public class Grade
 {
     public void Sgrade(char ch)
     {
         switch (ch)
         {
             case 'A':
                 Console.WriteLine("excellent");
                 break;
             case 'B':
                 Console.WriteLine("good");
                 break;
             case 'C':
                 Console.WriteLine("average");
                 break;
             case 'D':
                 Console.WriteLine("poor");
                 break;
             case 'E':
                 Console.WriteLine("very poor");
                 break;
             default:
                 Console.WriteLine("invalid");
                 break;
         }
         Console.ReadLine();
     }
 }
}*/

/*4. Student Grade Calculator
 Create a class `Student` with a method `CalculateGrade(int marks)`
that prints the grade based on marks:
- Marks >= 90 → "Grade A"
- Marks >= 75 and < 90 → "Grade B"
- Marks >= 60 and < 75 → "Grade C"
- Marks < 60 → "Fail"
 */
/*
namespace SwitchTest
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Student s = new Student();
            s.CalculateGrade(59);

        }
    }
    public class Student
    {
        public void CalculateGrade(int marks)
        {
            if(marks>=0 && marks <= 100)
            {
                if (marks >= 90)
                {
                    Console.WriteLine("Grade A");
                }
                else if (marks >= 75 && marks < 90)
                {                
                    Console.WriteLine("Grade B");
                }
                else if (marks >= 60 && marks < 75)
                {
                    Console.WriteLine("Grade C");
                }
                else if ( marks < 60)
                {
                    Console.WriteLine("Fail");
                }
            }
            else
            {
                Console.WriteLine("invalid");
            }
            Console.ReadLine();
        }
    }
}*/


/*5. Login Authentication Class
Create a class `Authenticator` with a method 
`Login(string username, string password)` 
that checks if the username and password match stored values (hardcoded).
- If both match, print "Login successful".
- If username is incorrect, print "Invalid username".
- If username is correct but password is incorrect, print "Invalid password".
*/
/*namespace SwitchTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Authenticator a = new Authenticator(); ;
            a.Login("subbu", "1234");
        }
    }
    public class Authenticator
    {
        public void Login(string username, string password)
        {
            if (username == "subbu")
            {
                if(password == "1234")
                {
                    Console.WriteLine("Login Successful");
                }
                else
                {
                    Console.WriteLine("invalid password");
                }

            }
            else if (username != "subbu")
            {
                Console.WriteLine("invalid username");
            }
            Console.ReadLine();
        }
    }
}*/


/*6. Triangle Type Checker
Create a class `Triangle` with a method `CheckType(int a, int b, int c)`
that takes lengths of three sides and prints:
- "Equilateral" if all sides are equal
- "Isosceles" if exactly two sides are equal
- "Scalene" if all sides are different
- If the sides cannot form a triangle, print "Invalid triangle".
*/
/*namespace SwitchTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Triangle T = new Triangle();
            T.CheckType(10, 10, 10);
        }
    }
    public class Triangle
    {
        public void CheckType(int a, int b, int c)
        {
            if (a == b && b == c)
            {
                Console.WriteLine("Equilateral");
            }
            else if (a == b || b == c || c == a)
            {
                Console.WriteLine("Isosceles");
            }
            else if (a != b && b != c && c != a)
            {
                Console.WriteLine("Scalene");
            }
            else
            {
                Console.WriteLine("invalid");
            }
            Console.ReadLine();
        }
    }
}*/


/*7. Employee Bonus Calculator
Create a class `Employee` with a method `CalculateBonus(int yearsOfService)` 
that returns bonus amount:
- If years of service > 10, bonus is 1000
- If years between 5 and 10 (inclusive), bonus is 500
- Otherwise, bonus is 0
*/

/*namespace SwitchTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Employee e = new Employee();
            int E = e.CalculateBonus(15);
            Console.WriteLine(E);
            Console.ReadLine();
        }
    }
    public class Employee
    {
        public int CalculateBonus(int yearsOfService)
        {
            if (yearsOfService > 10)
            {

                switch (yearsOfService)
                {
                    case 11:
                        if (yearsOfService==11)
                        { 
                            return 10000;
                        }
                        else
                        {
                            return 0;
                        }
                    case 12:
                        return 5000;
                    default:
                        return 1000;
                }
            }
            else if(yearsOfService>=5 && yearsOfService <= 10)
            {
                return 500;
            }
            else
            {
                return 0;
            
            }
            
        }
        
    }
}*/



namespace SwitchTest
{
    class Program
    {
        static void Main(string[] args)
        {
            bool[] B = new bool[4];
            B[0] = true;
            B[1] = false;
            B[2] = B[0];
            B[3] = B[1];

            Console.WriteLine(B[0]);
            Console.WriteLine(B[1]);
            Console.WriteLine(B[2]);
            Console.WriteLine(B[3]);
            Console.ReadLine();

        }
    }
}