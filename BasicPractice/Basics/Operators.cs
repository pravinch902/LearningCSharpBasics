using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice
{
    internal class Operators
    {
        public static void Run(int a, int b)
        {
            Console.WriteLine("Addition of two numbers is " + (a + b));
            Console.WriteLine("Subtraction of two numbers is " + (a - b));
            Console.WriteLine("Multiplication of two number is " + (a * b));
            Console.WriteLine("Division of two number is " + (a / b));
            Console.WriteLine("Modulus of two number is " + (a % b));
        }
    }
}
