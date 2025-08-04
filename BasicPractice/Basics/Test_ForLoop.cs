using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice
{
    internal class Test_ForLoop
    {
        public static void Run()
        {
            Console.WriteLine("Enter the number of iterations you want:");
            int n = Convert.ToInt32(Console.ReadLine());

            for(int i = 0; i < n; i++)
            {
                Console.WriteLine("I Love My India");
            }
        }
    }
}
