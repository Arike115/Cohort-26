using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_26
{
    //extension method is define
    public static class ExtensionCheck
    {
      
        public static bool IsGreaterThan<t>(this t value, t compareTo)
        {
            return Comparer<t>.Default.Compare(value, compareTo) > 0;
        }
    }
}
