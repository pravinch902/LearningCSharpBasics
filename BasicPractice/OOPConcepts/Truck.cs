using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice.OOPConcepts
{
    internal class Truck : Test_Inheritance
    {
        //int LoadCapacity;

        public void TruckHaul(int LoadCapacity)
        {
            Console.WriteLine("Haul of a truck is: " + LoadCapacity);
        }
    }
}
