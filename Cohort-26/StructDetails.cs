using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_26
{
    //struct 
    //structure def
    public struct StructDetails : Iperfection
    {
        public  int X;//FIELD
        public  int Y;

        //constructor
        public StructDetails(int u , int o)
        {
            X = u;
            Y = o;
        }

        public  void MyResult()
        {
            Console.WriteLine($"({X}, {Y})");
        }

    }


    public class work 
    {


    }

    public interface Iperfection
    { }



}
