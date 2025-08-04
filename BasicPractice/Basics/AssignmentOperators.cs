using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice.Basics
{ 
internal class AssignmentOperators
{
    public static void Run(int a, int b)
    {
        a += b;
        Console.WriteLine("The value of a after adding it to b is " + a);

        a -= b;
        Console.WriteLine("The value of a after subtracting b from it is " + a);

        a *= b;
        Console.WriteLine("The value of a after multiplying it with b is " + a);

        a /= b;
        Console.WriteLine("The value of a after dividing it by b is " + a);

        a %= b;
        Console.WriteLine("The value of a after Modulus with b is " + a);
    }
}
}
