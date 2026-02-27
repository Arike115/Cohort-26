using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_26
{
    //derived class (child class) can inherit from a base class (parent class) and can also have its own
    //additional properties and behaviors.
    public class Student : Course, IActivity 
    {
        public static void RegisterDept()
        {
            Console.WriteLine("Department registered successfully");
            // Code to register a student in a department
        }

        public void CheckActivity()
        {
            Console.WriteLine("activity checked");
        }

        public void DoActivity()
        {
            throw new NotImplementedException();
        }
    }
    public class Lecture : Student
    {

    }
    public class Library
    {

    }
}
