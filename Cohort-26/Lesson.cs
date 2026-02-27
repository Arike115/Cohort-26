using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_26
{
    //abstract class also known as base class is a class that cannot be instantiated on its own and is meant to be inherited by other classes.
    public abstract class Lesson 
    {
        public void StartLesson()
        {
            Console.WriteLine("Lesson started");
            // Code to start the lesson
        }

        //// Abstract method that must be implemented by derived classes
        public abstract void EndLesson();
    }


    public class Tutor : Lesson
    {
        public override void EndLesson()
        {
            Console.WriteLine("lesson has ended");
        }
    }
}
