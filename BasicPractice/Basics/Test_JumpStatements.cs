using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice
{
    internal class Test_JumpStatements
    {
        public static void Run()
        {
            int choice;
            int count = 0;

        Menu:  // Label used for `goto`

            while (true)
            {
                Console.WriteLine("\n=== MENU ===");
                Console.WriteLine("1. Count even numbers between 1 to 10");
                Console.WriteLine("2. Skip 5 and print all numbers from 1 to 10");
                Console.WriteLine("3. Exit");
                Console.Write("Enter your choice: ");

                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Even numbers between 1 to 10:");
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i % 2 != 0)
                                continue;  // Skip odd numbers
                            Console.Write(i + " ");
                        }
                        break;

                    case 2:
                        Console.WriteLine("Numbers from 1 to 10 (excluding 5):");
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i == 5)
                                continue;  // Skip 5
                            Console.Write(i + " ");
                        }
                        break;

                    case 3:
                        Console.WriteLine("Exiting program...");
                        break; 

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        goto Menu;  // Jumps back to menu label
                }

                if (choice == 3)
                    break;  // Breaks out of the while loop
            }

            Console.WriteLine("Program ended.");
        }

    }
}

