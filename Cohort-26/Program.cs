


using Cohort_26;
using System.Collections.Immutable;
using System.Threading.Tasks;

public class Program
{
    //Task in asynchronous programming
    //async programming is a programming paradigm that allows for non-blocking operations,
    //enabling a program to perform other tasks while waiting for long-running operations to complete.
    //This is particularly useful in scenarios such as I/O-bound operations,
    //where waiting for data from a file or network can cause the program to become unresponsive.
    //In C#, the async and await keywords are used to implement asynchronous programming.
    //The async keyword is used to declare a method as asynchronous,
    //allowing it to use the await keyword to pause execution until a task is complete.
    //When a method is marked as async, it can return a Task or Task<T> to represent the ongoing operation.


    //syncronous programming is a programming paradigm where tasks are executed sequentially,
    //one after the other. In this model, each task must complete before the next one begins.
    //This can lead to blocking behavior, especially when dealing with long-running operations
    //such as file I/O or network requests, as the program will wait for the current task to
    //finish before moving on to the next one.


    //private async static Task Main(string[] args) //behaviour //data
    //{
    //    GetBooks();
    //    await GetBooksAsync();
    //    await Getwords();


    //}

    //static async Task ReturnMethods()
    //{
    //    //GetBooks();
    //   await GetBooksAsync();
    //    await Getwords();


    //}

    ////synchronous method to get authors
    //static void GetBooks()
    //{
    //    List<Books> books = new List<Books>()
    //    {
    //        new Books { Id = 1, Name = "Book 1", Year = 2020, AuthorId = 1 },
    //        new Books { Id = 2, Name = "Book 2", Year = 2021, AuthorId = 2 },
    //        new Books { Id = 3, Name = "Book 3", Year = 2022, AuthorId = 3 }
    //    };
    //     Task.Delay(5000);
    //    foreach (var book in books)
    //    {
    //        Console.WriteLine($"Book ID: {book.Id}, Name: {book.Name}, Year: {book.Year}, Author ID: {book.AuthorId}");
    //    }
    //}

    ////asynchronous method to get authors
    //async static Task GetBooksAsync()
    //{
    //    List<Books> books = new List<Books>()
    //    {
    //        new Books { Id = 1, Name = "Book 1", Year = 2020, AuthorId = 1 },
    //        new Books { Id = 2, Name = "Book 2", Year = 2021, AuthorId = 2 },
    //        new Books { Id = 3, Name = "Book 3", Year = 2022, AuthorId = 3 }
    //    };
    //    // Simulate a delay for asynchronous operation
    //    foreach (var book in books)
    //    {
    //        Console.WriteLine($"Book ID: {book.Id}, Name: {book.Name}, Year: {book.Year}, Author ID: {book.AuthorId}");
    //    }
    //}

    //async static Task<string> Getwords ()
    //{
    //    return "Hello, World!";
    //}




    // These classes are intentionally empty for the purpose of this example. They are simply marker classes for the purpose of demonstration, contain no properties, and serve no other purpose.



    static async  Task Main(string[] args)
    {
        Coffee cup = PourCoffee();
        Console.WriteLine("coffee is ready");

        var  eggsTask = FryEggs(2);
        var hashBrownsTask =  FryHashBrowns(3);
        var toastTask = ToastBread(2);
        
       var toast = await toastTask;

        ApplyButter (toast);
        ApplyJam(toast);
        Console.WriteLine("Toast is ready");
        Juice oj = PourOJ();
        Console.WriteLine("Juice is ready");

        var eggs = await eggsTask;
        Console.WriteLine("eggs are ready");
        var hashBrowns = await hashBrownsTask;
        Console.WriteLine("hash browns are ready");
        Console.WriteLine("breakfast is ready");
    }

    private static Juice PourOJ()
    {
        Console.WriteLine("Pouring orange juice");
        return new Juice();
    }

    private static void ApplyJam(Toast toast)
    {
        Console.WriteLine("Putting jam on the toast");
    }

    private static void ApplyButter(Toast toast)
    {

        Console.WriteLine("Putting butter on the toast");
    }

    private async static Task<Toast> ToastBread(int slices)
    {
        for (int slice = 0; slice < slices; slice++)
        {
            Console.WriteLine("Putting a slice of bread in the toaster");
        }
        Console.WriteLine("Start toasting...");
        Task.Delay(3000).Wait();
        Console.WriteLine("Remove toast from toaster");

        return new Toast();
    }

    private async static Task<HashBrown> FryHashBrowns(int patties)
    {
        Console.WriteLine($"putting {patties} hash brown patties in the pan");
        Console.WriteLine("cooking first side of hash browns...");
        Task.Delay(3000).Wait();
        for (int patty = 0; patty < patties; patty++)
        {
            Console.WriteLine("flipping a hash brown patty");
        }
        Console.WriteLine("cooking the second side of hash browns...");
        Task.Delay(3000).Wait();
        Console.WriteLine("Put hash browns on plate");

        return new HashBrown();
    }

    private async static Task<Egg> FryEggs(int howMany)
    {
        Console.WriteLine("Warming the egg pan...");
        Task.Delay(3000).Wait();
        Console.WriteLine($"cracking {howMany} eggs");
        Console.WriteLine("cooking the eggs ...");
        Task.Delay(3000).Wait();
        Console.WriteLine("Put eggs on plate");

        return new Egg();
    }

    private static Coffee PourCoffee()
    {
        Console.WriteLine("Pouring coffee");
        return new Coffee();
    }




}
