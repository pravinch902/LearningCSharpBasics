using BasicPractice.Basics;
using BasicPractice.OOPConcepts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello C# I am Pravin");
            Console.WriteLine("This is going to be my practice programs with C#");


            //int a;
            //int b;
            //Console.ReadLine();
            //int c = a + b;
            // Console.WriteLine("The addition of given number " + a + " and " + b+" is " + c); // tradiotnal way
            //Console.WriteLine($"The addition of {a} and {b} is {c}"); // modern way of string interpolation
            //Console.WriteLine($"The addition of {a} and {b} is {a + b}"); // using expression

             //Console.WriteLine("Lets learn the operators in C#");
             /*Console.WriteLine("Enter the first number");
             String input1 = Console.ReadLine();
             int a = Convert.ToInt32(input1);
             Console.WriteLine("Enter the second number");
             String input2 = Console.ReadLine();
             int b = Convert.ToInt32(input2);
             */
            

            //Using arithmatic operators
            //Operators.Run(a,b);

            //Using assignment operators
            //AssignmentOperators.Run(a,b);

            //Using increment decrement operators
            //IncrementDecrement.Run(a, b);

            //Using Ternary Operators
            //TernaryOperator.Run(a, b);

            //Nested If Else
            //Nested_If_Else.Run(a, b);

            //Switch
            //Test_Switch.Run(a, b);

            //Nested Switch
            //TestNestedSwitch.Run();

            //While Loop
            //Test_WhileLoop.Run();

            //For Loop
            //Test_ForLoop.Run();

            //DO While
            //Test_DoWhile.Run();

            //Nested for loop example of printing Multiplication Table
            //TestNestedLoop.Run();

            //Jump Statements
            //Test_JumpStatements.Run();


            /* Learning OOPs Concepts in C# */

            //ClassAndObjects myCar = new ClassAndObjects("Toyota", "Camry", 2021, "Blue");
            //Console.WriteLine(myCar);

           /* Console.WriteLine("Constructor Practice Program");

            Test_Constructors t1 = new Test_Constructors();
            t1.DisplayInfo();

            Test_Constructors t2 = new Test_Constructors("Pravin", 25, "Automation Testing");
            t2.DisplayInfo();

            Test_Constructors t3 = new Test_Constructors("Ravi", 22);
            t3.DisplayInfo();
           */


        // Practice Inheritance
        /*    Car car = new Car();
            car.StartVehicle();
            car.DriveCar();
            car.StopVehicle();


            Truck truck = new Truck();
            truck.StartVehicle();
            truck.TruckHaul(30);
            truck.StopVehicle();
        */


        // Practice encapsulation
        /*Test_Encapsulation emp1 = new Test_Encapsulation();
            Console.WriteLine("Enter the name of the employee");
            emp1.EmpName = Console.ReadLine();

            Console.WriteLine("Enter the employee ID");
            emp1.EmpID = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter the salary");
            emp1.Salary = Convert.ToDouble(Console.ReadLine());

            emp1.DisplayDetails();


            Test_Encapsulation emp2 = new Test_Encapsulation();
            Console.WriteLine("Enter the name of the employee");
            emp2.EmpName = Console.ReadLine();

            Console.WriteLine("Enter the employee ID");
            emp2.EmpID = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter the salary");
            emp2.Salary = Convert.ToDouble(Console.ReadLine());

            emp2.DisplayDetails();

            */

            // Learning Abstraction with the example of Payment Process
            /*    
            Test_Abstraction_Payment p1 = new CreditCardPayment(5000);
            p1.ProcessPayment();
            p1.PaymentSummary();

            Console.WriteLine();

            Test_Abstraction_Payment p2 = new UPIPayments(2000);
            p2.ProcessPayment();
            p2.PaymentSummary();
            */

            // One more example to understand Abstraction
            Animal d = new Dog();
            d.MakeSound();
            
            Animal c = new Cat();
            c.MakeSound();


            Console.ReadKey();
        }
    }
}
