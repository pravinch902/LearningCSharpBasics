using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice.OOPConcepts
{
    class CreditCardPayment : Test_Abstraction_Payment
    {
        public CreditCardPayment(double amount) : base(amount) 
        { 
        }
        public override void ProcessPayment()
        {
            Console.WriteLine($"Processing credit card payment of ${amount}");
        }
    }
}
