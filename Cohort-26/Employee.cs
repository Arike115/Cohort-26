using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_26
{
    //Attribute is a way to add metadata to your code.
    //It allows you to provide additional information about your code elements, such as classes,
    //methods, properties, and fields.
    //This metadata can be used by the compiler, runtime, or other tools to perform various tasks,
    //such as code analysis, documentation generation, or even modifying the behavior of your code at runtime.

    public class Employee
    {
        [Obsolete("this method is no longer in use")]
        public static void AllStaffs()
        {
            Console.WriteLine("hello staffs");
        }

        public static string AllStaffs(string v)
        {
            return "hello staffs";
        }
    }
}
