using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice.OOPConcepts
{
    internal class UPIPayments : Test_Abstraction_Payment
    {
        public UPIPayments(double amount) : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine($"Processing UPI payment of ${amount}");
        }
    }
}
