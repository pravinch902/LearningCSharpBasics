using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice
{
    internal class TestNestedLoop
    {
        public static void Run()
        {
            Console.WriteLine("Enter a number till you want to print multiplication table");
            int n = Convert.ToInt32(Console.ReadLine());

            for(int i = 1; i <= n; i++)
            {
                for(int j = 1; j <= 10; j++)
                {
                    Console.Write($"{ i* j,5}");
                }
                Console.WriteLine();
            }
        }
    }
}
