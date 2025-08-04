using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice
{
    internal class Test_DoWhile
    {
        public static void Run()
        {
            Console.WriteLine("Enter numbers to add (enter 0 to stop)");

                int number;
                int sum = 0;

                do
                {
                    Console.WriteLine("Enter a number:");
                    number = Convert.ToInt32(Console.ReadLine()); 

                    sum += number;
                    Console.WriteLine("Sum is: " + sum);
                }
                while (number != 0);
            
        }
    }
}
