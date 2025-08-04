using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice
{
    internal class TernaryOperator
    {
        public static void Run(int a , int b)
        {
            //condition ? if true : if false 

            string result = (a > b) ? "True" : "False";
            Console.WriteLine("Is first number greater than the second: " + result);
        }
    }
}
