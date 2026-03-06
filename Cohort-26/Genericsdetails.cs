using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_26
{
    //generics
    public class Genericsdetails<T>
    {
        public static T Name; //field
        public static void WelcomText()
        {
            Console.WriteLine("hello everyone ");
        }

        public static void GoodbyeText(T data)
        {
            Console.WriteLine(data);
        }
    }
}
