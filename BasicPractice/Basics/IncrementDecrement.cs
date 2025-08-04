using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice
{
    internal class IncrementDecrement
    {
        public static void Run(int a, int b)
        {
            //++a
            Console.WriteLine("Value of a after doing ++a is: " + ++a);

            //b++;
            Console.WriteLine("Value of b after doing b++ is: " + b++);
        }
    }
}
