using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_26
{
    public class MethodDetails
    {
        int v = 45; //field
        int c; //field


        public static void Method1()
        {
            Console.WriteLine("This is method 1.");
        }

        public static string Method()
        {
            return "This is method 2.";
        }

        public static int Method3(int a, int b)
        {
            return a * b;
        }
        public static int Method3(int a, int b,int x)
        {
            return a * b;
        }


        public static void Method3(string name, int age)
        {
            Console.WriteLine($"My name is {name} and I am {age} years old.");
        }
    }
}
