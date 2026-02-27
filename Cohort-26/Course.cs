using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_26
{
    //inheritance is a fundamental object-oriented programming concept that allows a new class
    //(called a derived class or child class) to inherit
    //base class or parent class) properties and behaviors (fields and methods).
    public  class Course
    {

        public static void Enroll(Student student)
        {
            Console.WriteLine("Enroll done successfully");
            // Code to enroll a student in the course
        }

        public static void CheckCourseList()
        {
            Console.WriteLine("course list fetched");
            // Code to check the list of students enrolled in the course
        }

        public static void CheckCourseUnit()
        {
            Console.WriteLine("unit checked");
            // Code to check the course unit
        }
    }
}
