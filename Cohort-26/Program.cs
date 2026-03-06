

using Cohort_26;

public class Program
{
    
    private static void Main(string[] args) //behaviour //data
    {
        StructDetails stm = new StructDetails(45,67);
        stm.MyResult();

        Genericsdetails<string>.GoodbyeText("goodbye"); // developer
        Genericsdetails<int>.GoodbyeText(7893); // developer2
        Genericsdetails<int>.Name = 6783;
    }

}
