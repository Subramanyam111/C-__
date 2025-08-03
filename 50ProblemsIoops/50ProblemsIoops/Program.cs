using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//1. Print 1,2,3,..99,100 using for loop
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            {
                for (int i = 1; i <=100; i++)
                {
                    Console.WriteLine(i);
                }
                Console.ReadLine();
            }
        }
    }
}*/

//2. Print 0,2,4,6,..98,100 using for loop
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            {
                for (int i = 0; i <= 100; i=i+2)
                {
                    Console.WriteLine(i);
                }
                Console.ReadLine();
            }
        }
    }
}*/

//3. Print take a no find even or odd
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = 5;
            if (n%2==0)
            {
                Console.WriteLine("is even");
            }
            else
            {
                Console.WriteLine("is odd");
            }
            Console.ReadLine();
        }
    }
}*/


//4. swap with temp and without temp
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 5,b=10;
            int temp = a;
            a = b;
            Console.WriteLine(temp);
            Console.WriteLine(a);            
            Console.ReadLine();
       ---------------------------------
            a = a + b;
            b = a - b;
            a = a - b; ;
            Console.WriteLine(b);
            Console.WriteLine(a);
            Console.ReadLine();
        }
    }
}*/


//5. print 1-10 first line, 2-20 second line etc. up to 100.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <=10; i++)
            {
                for (int j = i; j <=10*i; j++)
                {
                    Console.Write(j+" ");
                }
                Console.WriteLine();
            }
            
            Console.ReadLine();
        }
    }
}*/


//6. read a char, find vowel are not with if else, with switch also
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            char c = 'a';
            switch (c)
            {
                case'a':
                case 'e':
                case 'i':
                case 'o':
                case 'u':
                case 'A':
                case 'E':
                case 'I':
                case 'O':
                case 'U':
                    Console.WriteLine("vowel");
                    break;
            }
            Console.ReadLine();
        }
    }
}
*/

//7. read age, find if a person is eligible for voting.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("enter your age = ");
            int age = Convert.ToInt32(Console.ReadLine());
            if (age>0&&age<=100)
            {
                if (age>18)
                {
                    Console.WriteLine("eligible for vote ");
                }
               else
                {
                    Console.WriteLine("not eligible for vote");
                }
            }
            else
            {
                Console.WriteLine("invalid age");
            }
            Console.ReadLine();
        }
    }
}*/




//8. take an array / list of 10 random numbers. print elements in reverse order.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            for (int i = arr.Length-1; i >=0; i--)
            {
                Console.Write(arr[i]+",");
            }
            Console.ReadLine();
        }
    }
}*/

//9. take an array / list of 10 random numbers. print alternate elements 0th, 2nd, 4th etc.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            for (int i = 0; i <arr.Length; i=i+2)
            {
                Console.Write(arr[i] + ",");
            }
            Console.ReadLine();
        }
    }
}*/

//10. take array 1/list1 with some random numbers. copy the elements of that array / list into a second
//array2 / list2.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            int[] arr2 =new int[arr.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                arr2[i] = arr[i];
                //Console.Write(arr2[i] + ",");
            }
            for (int i = 0; i < arr2.Length; i++)
            {
                Console.WriteLine(arr2[i]);
            }
            Console.ReadLine();
        }
    }
}*/
//11. take array 1/list1 with some random numbers. copy the elements of that array / list into a second
//array2 / list2 in reverse order
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            int[] arr2 = new int[arr.Length];            
            int a=0;
            for (int i =arr.Length-1; i >=0; i--)
            {
                arr2[a] = arr[i];              
                a++;
            }
            for (int i = 0; i < arr2.Length; i++)
            {
                Console.Write(arr2[i]+",");
            }
            
            Console.ReadLine();
        }
    }
}*/

//12. take an array / list of 10 random numbers. write logic to count how many even nos are there and
//how many odd numbers are there.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 0, 1, 2,66,3, 4, 5, 6, 7, 8, 9 ,23,45,12,56,90,76,45,34,23,45,57,56};
            int evens= 0;
            int odds = 0;
            for (int i =0; i<arr.Length; i++)
            {
                if (arr[i]%2==0)
                {
                    evens++;
                }
                else
                {
                    odds++;
                }
            }
            Console.WriteLine("there is "+evens+" even numbers and "+odds+" odd numbers in the array");
            Console.ReadLine();
        }
    }
}*/

//13. take an array / list of 10 random numbers. find big in that array / list. don't use the max()
//function.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 0, 1, 2,9, 23, 45, 12, 56, 45, 57};
            int n = arr[0];
            for (int i = 0; i < arr.Length; i++)
            {
                
                if (n<arr[i])
                {
                    n = arr[i];
                }
            }
            Console.WriteLine("biggest number in the array is "+n);
            Console.ReadLine();
        }
    }
}*/

//14. take an array / list of 10 random numbers. find even big and odd big in that array / list. don't use
//the max() function.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 0, 1, 2, 9, 23, 45, 12, 56, 45, 57 };
            int even = arr[0];
            int odd = arr[1];
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i]%2==0)
                {
                    if (even < arr[i])
                    {
                        even = arr[i];
                    }
                }
                else
                {
                    if (odd < arr[i])
                    {
                        odd = arr[i];
                    }
                }
            }
            Console.WriteLine("biggest even number in the array is " + even);
            Console.WriteLine("biggest odd number in the array is " + odd);
            Console.ReadLine();
        }
    }
}*/

//15. take an array / list of 10 random numbers. copy even numbers into array2/list2. copy odd
//numbers into array3/list3.don't use copy() or other copying methods.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 0, 1, 2, 9, 23, 45, 12, 56, 45, 57 };
            int num1 = 0;
            int num2 = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i]%2==0)
                {
                    num1++;
                }
                else
                {
                    num2++;
                }
            }
            int even = 0,odd=0;          
            int[] even_array = new int[num1];
            int[] odd_array = new int[num2];

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] % 2 == 0)
                {
                    even_array[even] = arr[i];
                    even++;
                }
                else
                {
                    odd_array[odd] = arr[i];
                    odd++;
                }
            }
            Console.WriteLine("even array :-");
            for (int i = 0; i <even_array.Length; i++)
            {
                Console.Write(even_array[i]+" ");
            }
            Console.WriteLine();
            Console.WriteLine("odd array :-");
            for (int i = 0; i < odd_array.Length; i++)
            {
                Console.Write(odd_array[i]+" ");
            }
            Console.ReadLine();
        }
    }
}
*/

//16. take arr1/list1, arr2/list2 with some random numbers. take an empty arr3/list3 of relevant size.
//copy first arr1/list1 into arr3/list3.copy the next arr2/list2 elements into arr3/list3.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] arr1 = {0, 1, 2, 3, 4, 5 };
            int[] arr2 = { 6, 7, 8, 9, 10,11};
            int[] arr3 = new int[arr1.Length+arr2.Length];
            for (int i = 0; i < arr3.Length; i++)
            {
                if (i<arr1.Length)
                {
                    arr3[i] = arr1[i];
                }
                else
                {
                    arr3[i] = arr2[i-arr1.Length];
                }
            }
            for (int i = 0; i < arr3.Length; i++)
            {
                Console.Write(arr3[i]+" ");
            }
            Console.ReadLine();
        }
    }
}
*/

//17. take an arr / list with some numbers. print even nos present in the even positions.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 10, 3, 4, 7, 6, 9, 12, 11, 13, 14 };
            Console.WriteLine("even numbers at even index position ");
            for (int i = 0; i < arr.Length; i++)
            {
                if (i%2==0)
                {
                    if (arr[i]%2==0)
                    {
                        Console.Write(arr[i]+" ");
                    }
                }
            }
            Console.ReadLine();
        }
    }
}
*/

//18. take 2 arrays / lists with some numbers. add both arrays / list into third array / list
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] arr1 = { 1, 2, 3, 4, 5 };
            int[] arr2 = { 10, 20, 30, 40, 50 };
            int[] arr3 = new int[arr1.Length];
            for (int i = 0; i < arr3.Length; i++)
            {
                arr3[i] = arr1[i] + arr2[i];
            }
            for (int i = 0; i < arr3.Length; i++)
            {
                Console.Write(arr3[i]+" ");
            }
            Console.ReadLine();
        }
    }
}*/
//19. take a string, reverse the string and print it. check if it is a palindrome string or not. 
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = "madam";
            string rev = "";
            for (int i = s.Length-1; i >=0; i--)
            {
                rev = rev+s[i];
            }
            Console.WriteLine("Reversed String: " + rev);
            if (rev==s)
            {
                Console.WriteLine("is palindrom string");
            }
            else
            {
                Console.WriteLine("is not palindrom string");
            }
            Console.ReadLine();
        }
    }
}*/

//20. take a string. count how many vowels are there in the string. you have considered both small
//letters and capital letters.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            string c = "The quick brown fox jumps over the lazy dog";
            int count = 0;
            for (int i = 0; i < c.Length; i++)
            {
                if (c[i]=='a' || c[i] == 'A' || c[i] == 'e' || c[i] == 'E' ||c[i] == 'i' || c[i] == 'I' | c[i] == 'o' || c[i] == 'O' ||c[i] == 'u' || c[i] == 'U')
                {
                    count++;
                }
            }
            Console.WriteLine(count);
            Console.ReadLine();
        }
    }
}*/

//21. take a string. replace vowels in the string with letter z.After that print the string.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            string c = "The quick brown fox jumps over the lazy dog";
            string res = "";
            for (int i = 0; i < c.Length; i++)
            {
                if (c[i] == 'a' || c[i] == 'A' || c[i] == 'e' || c[i] == 'E' || c[i] == 'i' || c[i] == 'I' | c[i] == 'o' || c[i] == 'O' || c[i] == 'u' || c[i] == 'U')
                {
                    res = res + 'z'; 
                }
                else
                {
                    res = res + c[i];
                }
            }
            Console.WriteLine(res);
            Console.ReadLine();
        }
    }
}*/
//22. take a string, count how many words are there. assume that there are no extra spaces in the
//string and there are no spaces at the beginning and and the end.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            string c = "The quick brown fox jumps over the lazy dog";
            int count = 1;
            for (int i = 0; i < c.Length; i++)
            {
                if (c[i] == ' ')
                {
                    count++;
                }               
            }
            Console.WriteLine(count+" words present in the string");
            Console.ReadLine();
        }
    }
}*/
//23. take 2 strings.find those 2 strings are anagrams. if 2 strings are of same length, and made up of
//same letters with dif combinations then it is anagram.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            string s1 = "listen";
            string s2 = "silent";

            char[] arr1 = s1.ToCharArray();
            char[] arr2 = s2.ToCharArray();

            Array.Sort(arr1);
            Array.Sort(arr2);

            string sorted1 = new string(arr1);
            string sorted2 = new string(arr2);

            if (sorted1==sorted2)
            {
                Console.WriteLine("anagrams");
            }
            else
            {
                Console.WriteLine("not anagrams");
            }
            Console.ReadLine();
        }
    }
}*/
//24. take a string. write logic to count how many no of times each letter is repeating in that string.
//[letter occurrences]
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            string u1 = "The quick brown fox jumps over the lazy dog @ #";
            string u = u1.ToLower();
            char[] arr = u.ToCharArray();
            Array.Sort(arr);
            HashSet<char> set = new HashSet<char>(arr);
            char[] result = new char[set.Count];
            set.CopyTo(result);
            string s = new string(result);
            for (int i = 0; i < s.Length; i++)
            {
                int count = 0;
                for (int j = 0; j < u.Length; j++)
                {
                    if (s[i]==u[j])
                    {
                        count++;
                    }
                }                
                    Console.WriteLine(s[i] + " : " + count);                                 
            }
            Console.WriteLine();
            Console.ReadLine();
        }
    }
}*/

//25. take a statement.print words in the reverse order.eg: "palle tech pvt ltd" . output : ltd pvt tech
//palle. student can use split() function
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            string str = "palle tech pvt ltd";
            string[] arr = str.Split(' ');
            for (int i = arr.Length-1; i >=0; i--)
            {
                Console.Write(arr[i]+" ");
            }
            Console.ReadLine();
        }
    }
}*/
//26. take a statement.print words in the reverse order.eg: "palle tech pvt ltd" . output : ellap hcet tvp
//dtl. student can use split() function
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            string str = "palle tech pvt ltd";
            string[] arr = str.Split();
            for (int i = 0; i < arr.Length; i++)
            {
                char[] ch = arr[i].ToCharArray();
                for (int j = ch.Length-1; j >=0; j--)
                {
                    Console.Write(ch[j]);
                }
                Console.Write(" ");
            }
            Console.ReadLine();
        }
    }
}*/
//27. take a string, print unique letters present in the string.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            string str = "palle tech pvt ltd";
            char[] arr = str.ToCharArray();
            HashSet<char> set = new HashSet<char>(arr);
            char[] r = new char[set.Count];
            set.CopyTo(r);
            Console.WriteLine("unique latters present in the string ");
            for (int i = 0; i < r.Length; i++)
            {
                int count = 0;
                for (int j = 0; j < str.Length; j++)
                {
                    if (r[i]==str[j])
                    {
                        count++;
                    }
                    
                }
                if (count==1)
                {
                    Console.Write(r[i]+" ");
                }
            }
            
            Console.ReadLine();
        }
    }
}*/
//28. take a string, print duplicate letters present in the string.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            string str = "palle tech pvt ltd";
            char[] arr = str.ToCharArray();
            HashSet<char> set = new HashSet<char>(arr);
            char[] r = new char[set.Count];
            set.CopyTo(r);
            Console.WriteLine("duplicate letters present in the string");
            for (int i = 0; i < r.Length; i++)
            {
                int count = 0;
                for (int j = 0; j < str.Length; j++)
                {
                    if (r[i] == str[j])
                    {
                        count++;
                    }

                }
                if (count>1)
                {
                    Console.WriteLine(r[i] + " : "+count);
                }
            }

            Console.ReadLine();
        }
    }
}*/
//29. prime number
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            
            
            for (int i = 2; i <=10; i++)
            {
                bool is_prime = true;
                for (int j = 2; j <i/2; j++)
                {
                    if (i%j==0)
                    {
                        is_prime = false;
                        break;
                    }
                }
                if (is_prime)
                {
                    Console.WriteLine(i+" ");
                }
            }
            Console.ReadLine();
            
        }
    }
}*/

//30. fibonacci series
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 0;
            int b = 1;
            Console.Write(a+" ");
            Console.Write(b+" ");
            for (int i = 1; i <8; i++)
            {
                int c = a + b;
                Console.Write(c+" ");
                a = b;
                b = c;
            }

            Console.ReadLine();
        }
    }
}*/

//31. factorial of a number
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int num = 5;
            int fact = 1;
            if (num>0)
            {
                for (int i = num; i > 0; i--)
                {
                    fact = fact * i;
                }

            }
            Console.WriteLine(fact);
            Console.ReadLine();
        }
    }
}*/

//32. palindrome number
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int num = 1234321;
            int original = num;
            int rev = 0;
            while (num>0)
            {
                int digit = num % 10;
                rev = rev * 10 + digit;
                num = num / 10;               
            }
            if (rev == original)
            {
                Console.WriteLine("is palindrome");
                Console.WriteLine(rev);
            }
            else
            {
                Console.WriteLine("not a palindrome");
            }
            Console.ReadLine();
        }
    }
}*/

//33. armstrong number
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int num = 153;
            int original = num;
            int arm = 0;
            while (num > 0)
            {
                int digit = num % 10;
                arm = arm+(digit*digit*digit);
                num = num / 10;
            }
            if (arm == original)
            {
                Console.WriteLine("is armstrong number");
                Console.WriteLine(arm);
            }
            else
            {
                Console.WriteLine("not a armstrong number ");
            }
            Console.ReadLine();
        }
    }
}*/
//34. sort the array / list, without using sort() function.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 5, 3, 2, 4, 1 };
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr.Length-(1+i); j++)
                {
                    if (arr[j]>arr[j+1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
            Console.WriteLine("array after sorting");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i]+" ");
            }
            Console.WriteLine(); 
            Console.ReadLine();
        }
    }
}*/

//35. take an array / list with some numbers.find the second biggest number with only one for loop.
//don't sort. don't use max()
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] a = { 5, 3, 2, 4, 1,4,5,10,10,5,1 };
            HashSet<int> arr1 = new HashSet<int>(a);
            int[] arr = arr1.ToArray();
            Array.Sort(arr);
            int temp = arr[0];
            for (int i = 0; i < arr.Length; i++)
            {
                temp = arr[arr.Length - 2];
            }
            Console.WriteLine(temp);
            Console.ReadLine();
        }
    }
}*/
//36. take an array / list with random 0's 1's.move 0's to left and 1's to right.don't sort.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] array = {0,0,1,1,1,0,1,0,0,1,0,1,1,0,1,0,0};
            int[] array2 = new int[array.Length];
            int count = 0;
            int count1 = array.Length-1;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i]== 0)
                {
                    array2[count] = array[i];
                    //Console.Write(array2[count]);
                    count++;
                }
                else
                {
                    if (array[i] == 1)
                    {
                        array2[count1] = array[i];
                        //Console.Write(array2[count1]);
                        count1--;
                    }
                }
                
            }            
            for (int i = 0; i < array2.Length; i++)
            {

                Console.Write(array2[i]);
            }
            
            Console.ReadLine();
        }
    }
}*/

//37. find the factorial of a number with recursion.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            factorial f = new factorial();
            f.F1(5);
            Console.WriteLine("factroial of a number is "+f.fact);
            Console.ReadLine();
        }
    }
    public class factorial
    {
        public int fact = 1;
        public void F1(int x)
        {
            fact = fact * x;
            x= x-1;
            if (x>0)
            {
                F1(x);
            }
        }
    }
}*/
//38. take a string. find the largest substring with unique letters. if any letter repeats you have to stop
//there.

//39. search for an element in the array / list.print the position. if element is not found, print -1.
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            bool found = false;
            int position = 0;
            int find = 4;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i]==find)
                {
                    position = i;
                    found = true;
                    break;
                }               
            }
            if (found)
            {
                Console.WriteLine("elemet found at the "+position+" index position");
            }
            else
            {
                Console.WriteLine("element not found");
                Console.WriteLine(-1);
            }
            Console.ReadLine();
        }
    }
}*/
//40.
//*
//**
//***
//****
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <=5; i++)
            {
                for (int j = 1; j <=i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}*/


//41.
//   *
//  * *
// * * *
//* * * *
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 5; i >= 1; i--)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(" ");
                }
                for (int j = 5; j >=i; j--)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}*/

//42.
//*****
//****
//***
//**
//*
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 5; i >0; i--)
            {
                for (int j = 1; j <=i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}*/

//43.
//*****
// ****
//  ***
//   **
//    *
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write(" ");
                }
                for (int j = 5; j > i; j--)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

            Console.ReadLine();
        }
    }
}*/

//44.
//1
//22
//333
//4444
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i < 5; i++)
            {
                for (int j = 1; j <=i; j++)
                {
                    Console.Write(i);
                }
                Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}*/

//45.
//1
//12
//123
//1234
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i < 5; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(j);
                }
                Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}*/

//46.
//a
//ab
//abc
//abcd
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i < 5; i++)
            {
                for (char ch = 'a'; ch < 'a'+i; ch++)
                {
                    Console.Write(ch);
                }
                Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}*/

//47.
//a
//bb
//ccc
//dddd
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i < 5; i++)
            {
                char ch = (char)('a' + i);   
                    for (int j = 0; j <=i; j++)
                    {
                        Console.Write(ch);
                    }
                
                Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}*/


//48.
//1
//23
//456
//78910
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int num = 0;
            for (int i = 1; i <5; i++)
            {
                for (int j = 0; j <i; j++)
                {
                    num++;
                    Console.Write(num);
                }
                Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}*/

//49.
//    *
//   ***
//  *****
// *******
//*********
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <=5; i++)
            {
                for (int j = 5; j > i; j--)
                {
                    Console.Write(" ");
                }
                for (int j = 1; j <i*2; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}*/

//50.
//*******
// *****
//  ***
//   *
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 5; i >0; i--)
            {
                for (int j = 5; j >i; j--)
                {
                    Console.Write(" ");
                }
                for (int j = 1; j <i*2; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

            Console.ReadLine();
        }
    }
}*/
//------------------------------------------------
//-------------------------------------------------
//printing primes in between two numbers 
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int num1 = 10;
            int num2 = 20;
            for (int i = num1; i <=num2; i++)
            {
                bool is_prime = true;
                for (int j = 2; j <=num2/2; j++)
                {
                    if (i%j==0)
                    {
                        is_prime = false;
                        break;
                    }
                }
                if (is_prime)
                {
                    Console.WriteLine(i);
                }
            }
            Console.ReadLine();
        }
    }
}*/


//finding the prime numbers in the array
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] num = {9,7,6,4,5,23,12,67,34,11};
            for (int i = 0; i < num.Length; i++)
            {
                bool is_prime = true;
                for (int j = 2; j < num[i]/2; j++)
                {
                    if (num[i]%j==0)
                    {
                        is_prime = false;
                        break;
                    }
                }
                if (is_prime)
                {
                    Console.Write(num[i]+",");
                }
                else
                {
                   // Console.WriteLine("not prime ");
                }
                //Console.WriteLine(num[i]);
            }
            Console.ReadLine();
        }        
    }
}*/

//fibonacci series and sum 
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int num1 = 0;
            int num2 = 1;
            int sum =num2; ;
            //Console.WriteLine(num1);
            //Console.WriteLine(num2);
            for (int i = 1; i < 9; i++)
            {
                int num3 = num1 + num2;
                //Console.WriteLine(num3);
                sum = sum + num3;
                num1 = num2;
                num2 = num3;
            }
            Console.WriteLine(sum);
            Console.ReadLine();
        }
    }
}*/


/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int num1 = 0;
            int num2 = 1;
            int num3=0;
            Console.WriteLine(num1);
            Console.WriteLine(num2);
            for (; num3 <=100;)
            {
                num3 = num1 + num2;
                if (num3<=100)
                {
                    Console.WriteLine(num3);
                    num1 = num2;
                    num2 = num3;
                }
                
            }
            Console.ReadLine();
        }
    }
}*/

//fibonacci series using while
/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int num1 = 0;
            int num2 = 1;
            Console.WriteLine(num1);
            Console.WriteLine(num2);
            while (true)
            {
                int num3 = num1 + num2;
                if (num3 > 50)
                {
                    break;
                }
                Console.WriteLine(num3);
                num1 = num2;
                num2 = num3;               
            }
            Console.ReadLine();
        }
    }
}*/


/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 0, 1, 5, 2, 5, 0, 9, 8, 7, 3, 1, 4, 4, 2, 6, 7, 8, 9, 5, 0, 3, 3, 6, 1, 2, 10, 11, 10, 5, 6, 7, 0, 8, 13, 21, 34,55, 89, 144, -1, -2, -3, 99, 100, 0, 1, 0, 1};

            //Array.Sort(arr);
            //Array.Reverse(arr);
            Array.IndexOf(arr, 10);
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i]+" ");
            }
            Console.WriteLine();
            Console.WriteLine(arr.Length);
            Console.WriteLine(Array.IndexOf(arr, 10));
            Console.WriteLine(Array.BinarySearch(arr,5));
            Console.ReadLine();
        }
    }
}*/

/*namespace _50ProblemsIoops
{
    class Program
    {
        static void Main(string[] args)
        {
            string s= "Hello, World! Welcome to C# Programming. Let's test: split, trim, replace, UpperCASE, lowercase, count, and more...";
            //Console.WriteLine(s.ToUpper());
            //Console.WriteLine(s.ToLower());
            //Console.WriteLine(s.Replace("e","*"));
            //Console.WriteLine(s.Substring(14,25));
            //Console.WriteLine(s.Trim());
            //string[] T = s.Split('e',' ');
            //for (int i = 0; i < T.Length; i++)
            //{
            //   Console.WriteLine(T[i]);
            //}
            //Console.WriteLine(T);
            Console.ReadLine();
        }
    }
}*/


