


using Cohort_26;
using System.Collections.Immutable;

public class Program
{
    //queue is a class that implements the IQueue interface.
        //It provides a first-in, first-out (FIFO) collection of objects.
        //It provides methods for adding items to the end of the queue and for removing items from the front of the queue.
        //It also provides properties for getting the number of items in the queue and for determining whether the queue is empty.
    //stack is a class that implements the IStack interface.
        //It provides a last-in, first-out (LIFO) collection of objects.
        //It provides methods for adding items to the top of the stack and for removing items from the top of the stack.
        //It also provides properties for getting the number of items in the stack and for determining whether the stack is empty.
    //dictionary is a class that implements the IDictionary interface.
        // It provides a collection of key-value pairs.
        // It provides methods for adding, removing, and checking for the presence of items in a collection.
        // It also provides properties for getting the number of items in the collection and for determining whether
        // the collection is read-only.
    private static void Main(string[] args) //behaviour //data
    {


        //first in first out 
        Queue<int> queuevalue = new Queue<int>();
            queuevalue.Enqueue(10);
            queuevalue.Enqueue(20);
            queuevalue.Enqueue(30);
            queuevalue.Enqueue(40);
            queuevalue.Enqueue(50);

        //var data1 = queuevalue.Dequeue();
        //Console.WriteLine(data1);

        //Console.WriteLine("result after dequeue");

        //foreach (var item in queuevalue)
        //{
        //    Console.WriteLine(item);
        //}

        //var data2 = queuevalue.Dequeue();
        //Console.WriteLine(data2);
        //foreach (var item in queuevalue)
        //{
        //    Console.WriteLine(item);
        //}

        //last in first out
        Stack<int> stackvalue = new Stack<int>();
        stackvalue.Push(10);
        stackvalue.Push(20);
        stackvalue.Push(30);
        stackvalue.Push(40);
        stackvalue.Push(50);


        var data3 = stackvalue.Pop();
        Console.WriteLine(data3);

        Console.WriteLine("result after dequeue");

        foreach (var item in stackvalue)
        {
            Console.WriteLine(item);
        }





        //Car car1 = new Car() { id = 1, Name = "BMW", Price = 50000, Model = 2020 };
        //Car car2 = new Car() { id = 2, Name = "Audi", Price = 60000, Model = 2021 };
        //Car car3 = new Car() { id = 3, Name = "Mercedes", Price = 70000, Model = 2022 };
        //Car car4 = new Car() {  id = 4, Name = "Toyota", Price = 30000, Model = 2019 };
        //Car car5 = new Car() {  id = 5, Name = "Honda", Price = 40000, Model = 2020 };
        //Car car6 = new Car() { id = 2, Name = "Ford", Price = 35000, Model = 2018 };

        //Dictionary<int, Car> carDictionary = new Dictionary<int, Car>();
        //carDictionary.Add(car1.id, car6);
        //carDictionary.Add(car2.id, car1);
        //carDictionary.Add(car3.id, car3);
        //carDictionary.Add(car4.id, car4);
        //carDictionary.Add(car5.id, car5);
        // foreach (var item in carDictionary)
        // {
        //     Console.WriteLine("key :{0} value :{1}",item.Key ,item.Value.Name );
        //}


        //Dictionary<string, int> nameAge = new Dictionary<string, int>();
        // nameAge.Add("Alice", 30);
        // nameAge.Add("Bob", 25);
        // nameAge.Add("Charlie", 35);
        // nameAge.Add("David", 28);
        // nameAge.Add("Eve", 32);

        // foreach (var item in nameAge)
        // {
        //     Console.WriteLine("key :{0}",item.Key );
        // }
    }

}
