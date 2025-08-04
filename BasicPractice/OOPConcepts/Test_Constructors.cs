using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice.OOPConcepts
{
    internal class Test_Constructors
    {
        // Fields or instance variables
        string name;
        int age;
        string course;

        //default constructor
        public Test_Constructors()
        {
            name = "Unknown";
            age = 0;
            course = "Not assigned";
        }

        //Parameterized constructor
        public Test_Constructors(string name, int age, string course)
        {
            this.name = name;
            this.age = age;
            this.course = course;
        }

        //Constructor Overloading
        public Test_Constructors(string name, int age)
        {
            this.name = name;
            this.age = age;
            this.course = "Undeclared";
        }

        //to display student info
        public void DisplayInfo()
        {
            Console.WriteLine($"\nStudent Details:");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Course: {course}");
        }

    }
}
