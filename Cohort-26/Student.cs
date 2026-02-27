using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_26
{
    public class Student
    {
        //access  modifier
        //public - accessible from anywhere
        //private - accessible only within the class
        //internal - accessible within the same assembly
        //protected - accessible within the class and its derived classes
        int v = 45; //field
        public static string Name = "John Doe"; //field
        public static string Course { get; set; } //property

        public static void Study()
        {
            Console.WriteLine("The student is studying.");
            AttendClass();
        }
         static void AttendClass()
        {
            Console.WriteLine("The student is attending class.");
        }
    }
}
