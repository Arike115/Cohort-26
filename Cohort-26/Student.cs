using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_26
{
    //xml documentation is a way to provide information about the code to other developers who may be using
    //or maintaining it in the future. It allows you to describe the purpose of classes, methods, properties,
    //and other code elements, as well as any parameters, return values, and exceptions that may be thrown.
    //This documentation can be generated into a readable format, such as HTML or XML files,
    //which can be easily accessed by developers when they need to understand how to use or modify the code.

    /// <summary>
    /// this class is about student details and information 
    /// about the student such as department, course, and year of study.
    /// </summary>
    public class Student
    {
        /// <summary>
        /// department method is used to display the department of the student. 
        /// It prints a message to the console indicating that the student is in the Computer Science Department.
        /// </summary>
        public void Department()
        {
            Console.WriteLine("I am a student in the Computer Science Department");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns>string</returns>
        #region coming back for restructuring
        public string Course()
        {
            return "I am taking the C# course";
        }
        #endregion
        /// <summary>
        /// 
        /// </summary>
        /// <param name="v"></param>
        /// <param name="y"></param>
        public void YearOfStudy(string v, int y)
        {
#warning: the code is meant to function here only do not inherit
            Console.WriteLine("I am in my second year of study");

        }
    }
}
