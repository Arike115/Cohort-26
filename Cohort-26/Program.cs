


using Cohort_26;
using System.Collections.Immutable;

public class Program
{
    //join in linq is joining 2 sequence of table together using common value
    //inner join 
    //left join or left outer join 
    //right join  or right outer join in linq is when 2 sequence of data are join together using a special common value in both tables
    //and it picks everything on the right hand side
    //cross join
    //group join 

    private static void Main(string[] args) //behaviour //data
    {
        List<Author> list = new List<Author>();
        list.Add(new Author { Name = "prof Ajayi", Address = "Ogba", Age = 45, Id = 101 });
        list.Add(new Author { Name = "Sis Grace", Address = "Ikeja", Age = 30, Id = 102 });
        list.Add(new Author { Name = "Dr Esther", Address = "VI", Age = 25, Id = 103 });
        list.Add(new Author { Name = "prof David", Address = "Lekki", Age = 50, Id = 104 });
        list.Add(new Author { Name = "prof Paul", Address = "Surulere", Age = 35, Id = 105 });
        list.Add(new Author { Name = "Dr Oluchi", Address = "Magodo", Age = 55, Id = 106 });

        List<Books> books = new List<Books>();

        books.Add(new Books { AuthorId = 101 , Name ="Lagos Life", Year = 2013, Id = 1 });
        books.Add(new Books { AuthorId = 104, Name = "Bread Of Life", Year = 1992, Id = 2 });
        books.Add(new Books { AuthorId = 103, Name = "Edet Lives in Calabar", Year = 2005, Id = 3 });
        books.Add(new Books { AuthorId = 105, Name = "Sugar Girl", Year = 2012, Id = 4});
        books.Add(new Books { AuthorId = 106, Name = "Yinka where is your husband", Year = 2024, Id = 5 });
        books.Add(new Books {  Name = "Campus Life", Year = 2023, Id = 1 });

        leftjoinandright(list, books);
        //join 

    }

    static void innerjoin (List<Author> authorlist, List<Books> booklist)
    {
        //innerjoin 
        //query syntax 
        var innerjoin = from a in authorlist
                        join b in booklist
                        on a.Id equals b.AuthorId
                        select new { 
                            BookName = b.Name,
                            Authorname = a.Name,
                            BookYear = b.Year,
                        };

        //method syntax
        var innerjoin2 = authorlist.Join(
                          booklist,
                          a => a.Id,
                          b => b.AuthorId,
                          (a, b) =>new
                          {
                              BookName = b.Name,
                              Authorname = a.Name,
                              BookYear = b.Year,
                              AuthorAge = a.Age,
                          });


        //foreach(var data in innerjoin)
        //{
        //    Console.WriteLine(" BookName:{0}   \n  AuthorName:{1}  \n  year:{2}", data.BookName,data.Authorname,data.BookYear);
        //}

        foreach (var data in innerjoin2)
        {
            Console.WriteLine(" BookName:{0}   \n  AuthorName:{1}  \n  year:{2}  \n  AuthorAge:{3}", data.BookName, data.Authorname, data.BookYear,data.AuthorAge);
        }


    }

    static void leftjoinandright(List<Author> authorlist, List<Books> booklist)
    {

        //left Join
        //query syntax 
        var leftjoin = from a in booklist //right
                       join b in authorlist //left
                       on a.AuthorId equals b.Id into a2
                       from a3 in a2.DefaultIfEmpty()
                       select new
                       {

                           AuthorName = a3?.Name ?? "N/A",
                           BookName = a.Name,

                       };

        //method syntax
        var leftjoin2 =booklist.GroupJoin(authorlist,
            a => a.AuthorId,
            b => b.Id,
            (a,b) => new {a,a2 = b}).SelectMany ( x => x.a2.DefaultIfEmpty () ,
            (a, b) => new
            {
                BookName = b.Name,
                Authorname = a?.a.Name ?? "N/A",
                 AuthorAge= b.Age,
                BookYear = a?.a.Year ?? 0,
            });


        foreach (var data in leftjoin)
        {
            Console.WriteLine(" BookName:{0}   \n    AuthorName:{1} \n ", data.BookName, data.AuthorName);
        }
    }

}
