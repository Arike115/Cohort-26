using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_26
{
    //instance class - a class that can be instantiated and can contain both static and non-static members
    public class Component
    {
        #region topics
        // This class is currently empty, but it can be used to define common properties or methods for components in the future.
        //a class consist of 
        //members - fields, properties, methods, constructors, etc.
        //field
        //property
        //method
        //constructor
        //access modifier
        //static vs instance members aka static and nonstatic
        //destructor
        //indexer
        //events
        #endregion

        public int y = 90;
        public static int x = 45;
        public string Name { get; set; }
        public static string Course { get; set; }

        public void InstanceMethod()
        {
            Console.WriteLine("This is an instance method.");
            Console.WriteLine($"The value of y is {y}.");
            Console.WriteLine($"The value of x is {x}.");
        }
        public static void StaticMethod()
        {
            Console.WriteLine("This is a static method.");
            Console.WriteLine($"The value of x is {x}.");

        }
    }
}
