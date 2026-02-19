
public class Program
{
    //conditional statements
    //nonConditional statements

    //1 conditional statement   
    //if else statement
    //switch statement
    private static void Main(string[] args) //behaviour //data
    {
        NonConditionalStatements();

        //string y = "hello";
        ////if else statement
        //if(20 == 10 && 20 > 10)
        //{
        //    Console.WriteLine("20 is equal 10");
        //}
        //else
        //{
        //    Console.WriteLine("20 is not equal to 10");
        //}

        ////switch case statement

        //int day = 90;
        //switch(day)
        //{
        //    case 1:
        //        Console.WriteLine("Monday");
        //        break;
        //    case 2:
        //        Console.WriteLine("Tuesday");
        //        break;
        //    case 3:
        //        Console.WriteLine("Wednesday");
        //        break;
        //    case 4:
        //        Console.WriteLine("Thursday");
        //        break;
        //    case 5:
        //        Console.WriteLine("Friday");
        //        break;
        //    case 6:
        //        Console.WriteLine("Saturday");
        //        break;
        //    case 7:
        //        Console.WriteLine("Sunday");
        //        break;
        //    default:
        //        Console.WriteLine("Invalid day");
        //        break;
        //}
    }

    private static void NonConditionalStatements()
    {
        //loops
        //int y = 67;
        //int[] x = {1, 2, 3, 4, 5,56,78,90,12,23,14,13,45}; //array

        //foreach(int i in x)
        //{
        //   int u = i;
        //    Console.WriteLine(u--);
        //}


        //for loop
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine(i);
        }
        Console.WriteLine("for******************************");
        ////while loop
        int j = 0;
        while (j < 15)
        {
            Console.WriteLine(j);
            j++;
        }
        Console.WriteLine("while******************************");

        ////do while loop
        int k = 0;
        do
        {
            Console.WriteLine(k);
            k++;
        } while (k == 5);
    }
}
