using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice.OOPConcepts
{
    internal class Test_Inheritance
    {
        string make;
        string model;
        int year;

        public void StartVehicle()
        {
            Console.WriteLine("Vehicle is starting");
        }

        public void StopVehicle()
        {
            Console.WriteLine("Vehicle is stopped");
        }
    }
}
