using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice
{
    internal class Test_WhileLoop
    {
        public static void Run()
        {
            Console.WriteLine("Enter the number of iterations you want:");
            int n = Convert.ToInt32(Console.ReadLine());
            int a = 1;

            while ( a <= n )
            {
                Console.WriteLine("I Love My India");
                a++;    
            }
            
        }
    }
}
