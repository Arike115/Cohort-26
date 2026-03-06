
using Cohort_26;
using System.Net.Http.Headers;

public delegate bool PromotionDelegate(Student student);

public class Program
{
    
    private static void Main(string[] args) //behaviour //data
    {
        List<Student> stud = new List<Student>();
        stud.Add(new Student { Id = 1, Name = "Alice", Level = 100, Grade = 4.0 });
        stud.Add(new Student { Id = 2, Name = "Bob", Level = 200, Grade = 3.51 });
        stud.Add(new Student { Id = 3, Name = "Charlie", Level = 100, Grade = 2.21 });
        stud.Add(new Student { Id = 4, Name = "Diana", Level = 300, Grade = 3.99 });
        stud.Add(new Student { Id = 5, Name = "Eve", Level = 200, Grade = 2.20 });

        //=> lamda expression is a concise way to represent an anonymous method using a special syntax.
        //It is often used in LINQ queries and when working with delegates or events.

        Student.Promote(stud, s => s.Grade >= 3.5);
        //PromotionDelegate promotionDelegate = new PromotionDelegate(IsEligibleForPromotion2);
        //Student.Promote(stud, promotionDelegate);

    }

    //public static bool IsEligibleForPromotion(Student student)
    //{
    //    return student.Grade >= 3.5;
    //}

    //public static bool IsEligibleForPromotion2(Student student)
    //{
    //    return student.Id >= 2;
    //}

}
