using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassMethod
{
   /* public class AgeValidator
    {
        public void CheckEligibility(int age)
        {
            if (age >= 18)
            {
                Console.WriteLine("eligible for vote");
                //return "eligible for vote";
            }
            else
            {
                Console.WriteLine("nor eligible for vote");
                //return "nor eligible for vote";
            }
            Console.ReadLine();
        }
    }*/

    public class TemperatureConverter
    {
        public double ConvertToFahrenheit(double celsius)
        {
            if (celsius > -273.15)
            {
                double fahrenheit = (celsius * 9 / 5) + 32;
                return fahrenheit;
            }
            else
            {
                Console.WriteLine("Invalid temperature");
                return -1;
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            /*1. Age Validator Class
            Create a class `AgeValidator` with a method `CheckEligibility(int age)` 
            that checks if a person is eligible to vote.
            - If age is 18 or more, print "Eligible to vote".
            - Otherwise, print "Not eligible to vote".
            */
            //AgeValidator A= new AgeValidator();
            //A.CheckEligibility(20);
            //Console.WriteLine(res);
            //Console.ReadLine();

            /*2. Temperature Converter with Condition
            Create a class `TemperatureConverter` with a method 
            `ConvertToFahrenheit(double celsius)` that converts Celsius to Fahrenheit but only if the 
            temperature is above -273.15 (absolute zero).
            - If input is valid, return Fahrenheit value.
            - If input is invalid, print "Invalid temperature" and return -1.
            */


            TemperatureConverter tc = new TemperatureConverter();
            double result1 = tc.ConvertToFahrenheit(200);
            Console.WriteLine(result1+"F");
            Console.ReadLine();
        }
    }
}
