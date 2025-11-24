using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace _26_Exception_Handling
{
    internal class Program
    {
        class Calculator
        {
            public double Divide(int numerator, int denominator)
            {
                if (denominator == 0)
                {
                    throw new DivideByZeroException("Denominator cannot be zero.");
                }

                return (double)numerator / denominator;
            }

            public int ParseInput(string input)
            {
                try
                {
                    int number = int.Parse(input);
                    return number;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Input string is not in a correct format.");
                    return -1;
                }
                catch (OverflowException)
                {
                    Console.WriteLine("The number is too large or too small.");
                    return -1;
                }
            }   
        }
        
        static void Main(string[] args)
        {
            Calculator ccl = new Calculator();
            
            Console.Write("Enter number for division: ");
            int numerator = ccl.ParseInput(Console.ReadLine());
            Console.Write("Enter number for division: ");
            int denominator = ccl.ParseInput(Console.ReadLine());
            if (numerator == -1 || denominator == -1)
            {
                Console.WriteLine("Invalid input(s). Exiting program.");
                return;
            }
            
            try
            {
                double result = ccl.Divide(numerator, denominator);
                Console.WriteLine($"Result :{result}");

            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
