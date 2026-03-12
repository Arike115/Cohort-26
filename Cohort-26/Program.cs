

public class Program
{

    //exceptions handling is a way to handle errors in a controlled manner.
    //It allows developers to write code that can gracefully handle unexpected situations without crashing the program.
    //In C#, exceptions are represented by the Exception class and its derived classes.
    private static void Main(string[] args) //behaviour //data
    {
        try
        {
            int[] mynumber = { 1, 2, 3, 4, 5 };
            Console.WriteLine(mynumber[6]);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred. Please try again later");
        }
        finally
        {
            Console.WriteLine("This block will always execute.");
        }


    }

    

}
