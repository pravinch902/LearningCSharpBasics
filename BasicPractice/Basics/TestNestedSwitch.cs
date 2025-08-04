using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice
{
    internal class TestNestedSwitch
    {
        public static void Run()
        {
            Console.WriteLine("Enter the department IT/HR:");
            string dept = Console.ReadLine();

            Console.WriteLine("Enter the role: 1 for Manager and 2 for Employee");
            int role = Convert.ToInt32(Console.ReadLine());

            switch(dept)
            {
                case "IT":
                    switch(role)
                    {
                        case 1:
                            Console.WriteLine("IT Manager");
                            break;
                        case 2:
                            Console.WriteLine("IT Employee");
                            break;
                        default:
                            Console.WriteLine("Unkown role in IT");
                            break;
                    }

                    break;

                case "HR":
                    switch(role)
                    {
                        case 1:
                            Console.WriteLine("HR Manager");
                            break;
                        case 2:
                            Console.WriteLine("HR Employee");
                            break;
                        default:
                            Console.WriteLine("Unkown role in HR");
                            break;
                    }
                    break;

                default:
                    Console.WriteLine("Unkown department");
                    break;


            }
            Console.ReadKey();
        }
    }
    
}
