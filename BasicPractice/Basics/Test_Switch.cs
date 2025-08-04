using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice
{
    internal class Test_Switch
    {
        public static void Run(int a, int b)
        {
            switch(a)
            {
                case 1:
                    Console.WriteLine("First input is 1");
                    break;
                case 2:
                    Console.WriteLine("First input is 2");
                    break;
                case 3:
                    Console.WriteLine("First input is 3");
                    break;
                default:
                    Console.WriteLine("First input is not between 1 to 3");
                    break;

            }

        }
    }
}
