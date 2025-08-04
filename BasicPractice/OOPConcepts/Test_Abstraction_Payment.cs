using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice.OOPConcepts
{
    abstract class Test_Abstraction_Payment
    {
        protected double amount;
        string transactionID;

        public Test_Abstraction_Payment(double amount)
        { 
             this.amount = amount; 
        }

        public abstract void ProcessPayment();

        public void PaymentSummary()
        {
            Console.WriteLine("Thank you for your payemnt");
        }
        

    }


}
