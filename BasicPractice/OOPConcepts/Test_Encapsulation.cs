using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice.OOPConcepts
{
    internal class Test_Encapsulation
    {
        private int empID;
        private string empName;
        private double salary;

        public int EmpID
        {
            get { return empID; } 
            set {
                if (value > 0)
                    empID = value;
                else
                    Console.WriteLine("Employee ID must be positive");
            }
        }

        public string EmpName
        {
            get { return empName; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    empName = value;
                else
                    Console.WriteLine("Employee name cannot be empty");
            }
        }

        public double Salary
        {
            get { return salary; }
            set
            {
                if (value > 10000)
                    salary = value;
                else
                    Console.WriteLine("Salary must be at least 10000");
            }
        }

        public void DisplayDetails()
        {
            Console.WriteLine("Employee Details are as follows:");
            Console.WriteLine($"Emp ID is: {empID}");
            Console.WriteLine($"Emp name is: {empName}");
            Console.WriteLine($"Salary is: {salary}");
            Console.WriteLine("_________________________");
        }
          
            
    }
}
