

using Cohort_26;

public class Program
{
    
    private static void Main(string[] args) //behaviour //data
    {
        const int x = 78;
       Console.WriteLine(x);
        WeekDays wr = WeekDays.Monday;
        Console.WriteLine(wr);
       
        //instantiation of class tutor
        Tutor tutor = new Tutor();
        tutor.StartLesson();
        tutor.EndLesson();
        Student student = new Student();
        student.CheckActivity();



        //Student.CheckCourseList(); 
        //Course.CheckCourseUnit();
    }

}
