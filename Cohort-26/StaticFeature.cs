using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_26
{
    //static class - a class that cannot be instantiated and can only contain static members
    public static class StaticFeature
    {
        static int v = 45; //field
        public static string Name = "John Doe"; //field
        public static string Course { get; set; } //property

        public static void Feature()
        {
            Console.WriteLine("The is a static feature");
        }
    }
}
