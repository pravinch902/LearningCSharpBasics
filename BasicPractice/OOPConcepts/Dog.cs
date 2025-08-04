using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice.OOPConcepts
{
    internal class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Dog makes sound as bhow bhow!!");
        }
    }
}
