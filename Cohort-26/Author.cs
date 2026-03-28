using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_26
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public int Age { get; set; }
    }

    public class Books
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Year { get; set; }
        public int AuthorId  { get; set; }

    }
}
