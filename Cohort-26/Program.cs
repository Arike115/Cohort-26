


using Cohort_26;
using System.Collections.Immutable;

public class Program
{
    //linq is a query language that is used to query data from a collection of objects.
    //It is a powerful tool that allows you to write complex queries in a simple and readable way.
    //It is also a great way to learn about functional programming concepts such as lambda expressions,
    //extension methods, and deferred execution.

    private static void Main(string[] args) //behaviour //data
    {
        List<Car> cars = new List<Car>()
        {
            new Car(){id=1,Name="Toyota",Price=20000,Model=2020},
            new Car(){id=2,Name="Honda",Price=25000,Model=2021},
            new Car(){id=3,Name="Ford",Price=30000,Model=2022},
            new Car(){id=4,Name="BMW",Price=40000,Model=2023},
            new Car(){id=5,Name="Audi",Price=50000,Model=2024},
        };

        //query syntax
        var query = from car in cars
                    where car.Price > 25000
                    select car;


        //method or fluent syntax
        var query2 = cars.Where(car => car.Price > 25000).Select(car => car);

        foreach (var car in query)
        {
            Console.WriteLine($"Car Name: {car.Name}, Price: {car.Price}, Model: {car.Model}");
        }
        foreach (var car in query2)
        {
            Console.WriteLine($"Car Name: {car.Name}, Price: {car.Price}, Model: {car.Model}");

        }

    }
}
