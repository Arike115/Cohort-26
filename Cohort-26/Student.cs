using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_26
{

    //delegate is a type that represents references to methods with a particular parameter list and return type.
    //When you instantiate a delegate, you can associate its instance with any method with a compatible signature
    //and return type. You can invoke (or call) the method through the delegate instance.
    public class Student
    {
        //int x = 10;
        public int Id { get; set; }
        public string Name { get; set; }
        public int Level { get; set; }
        public double Grade { get; set; }

       

        public static void Promote(List<Student> studentlist, PromotionDelegate iseligible)
        {
            foreach (Student student in studentlist)
            {
                if (iseligible(student))
                {
                    student.Level += 100;
                    Console.WriteLine($"{student.Name} has been promoted to level {student.Level}.");
                }
                else
                {
                    Console.WriteLine($"{student.Name} has not been promoted. Grade: {student.Grade}");
                }
            }
        }
    }
}
