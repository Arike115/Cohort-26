


using System.Collections.Immutable;

public class Program
{
    //icollection is the base interface for all collection types in C#. It provides methods for adding, removing, and checking for the presence of items in a collection. It also provides properties for getting the number of items in the collection and for determining whether the collection is read-only.
    //ienumerable is an interface that represents a collection of objects that can be enumerated. It provides a method for getting an enumerator that can be used to iterate through the collection. It is the base interface for all non-generic collections in C#.
    //ilist is an interface that represents a collection of objects that can be accessed by index. It provides methods for adding, removing, and checking for the presence of items in a collection. It also provides properties for getting the number of items in the collection and for determining whether the collection is read-only.
    //list is a class that implements the IList interface. It provides a dynamic array that can grow and shrink as needed. It provides methods for adding, removing, and checking for the presence of items in a collection. It also provides properties for getting the number of items in the collection and for determining whether the collection is read-only.
    //queue is a class that implements the IQueue interface. It provides a first-in, first-out (FIFO) collection of objects. It provides methods for adding items to the end of the queue and for removing items from the front of the queue. It also provides properties for getting the number of items in the queue and for determining whether the queue is empty.
    //stack is a class that implements the IStack interface. It provides a last-in, first-out (LIFO) collection of objects. It provides methods for adding items to the top of the stack and for removing items from the top of the stack. It also provides properties for getting the number of items in the stack and for determining whether the stack is empty.
    //dictionary is a class that implements the IDictionary interface. It provides a collection of key-value pairs. It provides methods for adding, removing, and checking for the presence of items in a collection. It also provides properties for getting the number of items in the collection and for determining whether the collection is read-only.
    private static void Main(string[] args) //behaviour //data
    {
        List<string> list = new List<string>();
        list.Add("Rice");
        list.Add("Beans");
        list.Add("Yam");
        list.Add("Plantain");
        list.Add("Egg");
           
      //enumerableDisplay(list);
      //ListDisplay(list);
         CollectionDisplay(list);
    }

    static void CollectionDisplay (ICollection<string> collection)
    {
       collection.Add("Fish");
        collection.Remove("Egg");
            foreach(var item in collection)
            {
                Console.WriteLine(item);
        }
    }

    static void ListDisplay(IList<string> collection)
    {
        collection.Add("Water");
        collection.Insert(2,"Bread");
        foreach(var item in collection)
        {
            Console.WriteLine(item);
        }
    }
    static void enumerableDisplay(IEnumerable<string> collection)
    {
        var result = collection.Last();
        Console.WriteLine(result);
    }
}
