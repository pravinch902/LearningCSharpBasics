using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice
{
    internal class Nested_If_Else
    {
        public static void Run(int a, int b)
        {
            if (a >  b)
            {
                if (a > 50)
                    Console.WriteLine($"First input {a} is greater than second and its greater than 50 too");
                else
                    Console.WriteLine($"First input is greater than second but not more than 50");

            }

        }
    }
}
