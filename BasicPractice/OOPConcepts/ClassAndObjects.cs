using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPractice.OOPConcepts
{ 
internal class ClassAndObjects
{
        string make;
        string model;
        int year;
        string color;

        public ClassAndObjects(string make, string model, int year, string color)
        {
            this.make = make;
            this.model = model;
            this.year = year;
            this.color = color;
        }

        public override string ToString()
        {
            //tradional way of string concatenation
            /*return "Car make is " + make +
                    "\nCar model is " + model +
                    "\nCar year is " + year +
                    "\nCar color is " + color;
            */
            //string interpolation
            return $"Care make is : {make}" +
                   $"\nCar model is : {model}" +
                    $"\nCar year is : {year}" +
                    $"\nCar color is : {color}";
        }
/*
        public string GetMake()
            { 
            return make; 
            }

        public string GetModel()
        {
            return model;
        }

        public int GetYear() 
        { 
            return year;
        }

        public string GetColor()
        {
            return color;
        }
*/
    }
}