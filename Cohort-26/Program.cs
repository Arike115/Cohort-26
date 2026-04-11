


using Cohort_26;
using System.Collections.Immutable;

public class Program
{
    //filtering is the process of selecting a subset of elements from a collection based on a specified
    //condition or criteria. It allows you to retrieve only the elements that meet certain requirements,
    //effectively narrowing down the data set to those that are relevant to your needs.
    //Filtering is commonly used in programming and data manipulation to extract specific information from larger
    //collections, such as lists, arrays, or databases. where 
    //projecting
    //setoperators
    //qantifiers
    //aggregation
    //element operators
    //ordering
    //conversion method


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


        //filtering 
        //method syntax 
        var filteredCars = cars.Where(car => car.id > 2).ToList();

        //query syntax
        var filteredCars2 = from car in cars
                            where car.id > 2
                            select car;


        //foreach (var car in filteredCars)
        //{
        //    Console.WriteLine($"Id: {car.id}, Name: {car.Name}, Price: {car.Price}, Model: {car.Model}");
        //}

        //Console.WriteLine("query syntax *****************");
        // foreach (var car in filteredCars2)
        //{
        //    Console.WriteLine($"Id: {car.id}, Name: {car.Name}, Price: {car.Price}, Model: {car.Model}");
        //}
        //Projection();
        //setOperators();
        //quantifiers();
        //aggregation();
        //elementOperators();
        ordering();
    }

    static void Projection()
    {
        List<Car> cars = new List<Car>()
        {
            new Car(){id=1,Name="Toyota",Price=20000,Model=2020},
            new Car(){id=2,Name="Honda",Price=25000,Model=2021},
            new Car(){id=3,Name="Ford",Price=30000,Model=2022},
            new Car(){id=4,Name="BMW",Price=40000,Model=2023},
            new Car(){id=5,Name="Audi",Price=50000,Model=2024},
        };
        //projection
        //selecting specific properties from a collection of objects and
        //creating a new collection that contains only those properties.

        //method syntax 
        var projectedCars = cars.Where(c => c.id > 2).Select(car => new { car.Name });
        //query syntax
        var projectedCars2 = from car in cars
                             select new { car.Price, car.Model };
        foreach (var car in projectedCars)
        {
            Console.WriteLine($"Name: {car.Name}");
        }
        Console.WriteLine("query syntax *****************");
        foreach (var car in projectedCars2)
        {
            Console.WriteLine($"Name: {car.Model}, Price: {car.Price}");
        }
    }

    static void setOperators()
    {
        int[] Numbers = { 1, 2, 3, 4, 5, 7, 8, 9, 2, 8 };
        int[] Numbers2 = { 4, 5, 6, 7, 8, 9, 10, 22, 34, 55, 6 };
        //set operators
        //union
        var unionCars = Numbers.Union(Numbers2);
        //intersect
        var intersectCars = Numbers.Intersect(Numbers2);
        //except
        var exceptCars = Numbers.Except(Numbers2);

        var distinctcar = Numbers.Distinct();
        foreach (var car in distinctcar)
        {
            Console.WriteLine($"numbers {car}");
        }
    }

    static void quantifiers()
    {
        int[] Numbers = { 1, 2, 3, 4, 5, 7, 8, 9, 2, 8 };
        //quantifiers
        //all
        var allGreaterThanZero = Numbers.All(n => n > 0);
        //any
        var anyGreaterThanTen = Numbers.Any(n => n < 10);
        //contains
        var containsFive = Numbers.Contains(5);

        Console.WriteLine(allGreaterThanZero);
        Console.WriteLine(anyGreaterThanTen);
        Console.WriteLine(containsFive);
    }

    static void aggregation()
    {
        int[] Numbers = { 1, 2, 3, 4, 5, 7, 8, 9, 2, 8 };
        //aggregation
        //count
        var count = Numbers.Count();
        //sum
        var sum = Numbers.Sum();
        //average
        var average = Numbers.Average();
        //min
        var min = Numbers.Min();
        //max
        var max = Numbers.Max();

        var aggregate = Numbers.Aggregate((a, b) => a * b); //custom aggregation using a lambda expression
        Console.WriteLine($"Count: {count}");
        Console.WriteLine($"Sum: {sum}");
        Console.WriteLine($"Average: {average}");
        Console.WriteLine($"Min: {min}");
        Console.WriteLine($"Max: {max}");
        Console.WriteLine($"Aggregate (Sum): {aggregate}");
    }

    static void elementOperators()
    {
        int[] Numbers = { 1, 2, 3, 4, 5, 7, 8, 9, 2, 18,20,25,2 };
        int[] Numbers2 = { };
        //element operators
        //first
        var first = Numbers.First();
        //firstordefault
        var firstOrDefault = Numbers.FirstOrDefault(n => n > 10); //returns default value (0 for int) if no element satisfies the condition
        //last
        var last = Numbers.Last();
        //lastordefault
        var lastOrDefault = Numbers.LastOrDefault(n => n > 10); //returns default value (0 for int) if no element satisfies the condition
        //single
        var single = Numbers.Single(n => n == 5); //throws an exception if there is not exactly one element that satisfies the condition
        //singleordefault
        var singleOrDefault = Numbers.SingleOrDefault(n => n == 10); //returns default value (0 for int) if there is not exactly one element that satisfies the condition

        var elementAt = Numbers.ElementAt(3); //returns the element at the specified index (0-based)
        var elementAtOrDefault = Numbers.ElementAtOrDefault(10); //returns default value (0 for int) if the index is out of range
        Console.WriteLine($"First: {first}");
        Console.WriteLine($"FirstOrDefault: {firstOrDefault}");
        Console.WriteLine($"Last: {last}");
        Console.WriteLine($"LastOrDefault: {lastOrDefault}");
        Console.WriteLine($"Single: {single}");
        Console.WriteLine($"SingleOrDefault: {singleOrDefault}");
        Console.WriteLine($"element: {elementAt} ");
        Console.WriteLine($"elementAtOrDefault: {elementAtOrDefault}");
    }

    static void ordering()
    {
        int[] Numbers = { 1, 2, 3, 4, 5, 7, 8, 9, 2, 18 };
        //ordering
        //orderby
        var orderedNumbers = Numbers.OrderBy(n => n); //ascending order
        var orderedNumbersDescending = Numbers.OrderByDescending(n => n); //descending order
        //thenby
        var thenByNumbers = Numbers.OrderBy(n => n % 2).ThenBy(n => n); //first order by even/odd, then by value
        Console.WriteLine("Ordered Numbers (Ascending):");
        foreach (var number in orderedNumbers)
        {
            Console.WriteLine(number);
        }
        Console.WriteLine("Ordered Numbers (Descending):");
        foreach (var number in orderedNumbersDescending)
        {
            Console.WriteLine(number);
        }
        Console.WriteLine("ThenBy Numbers:");
        foreach (var number in thenByNumbers)
        {
            Console.WriteLine(number);
        }
    }
}
