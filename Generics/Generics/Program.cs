using Generics.Models;
using Generics.Services;

class Program
{
    static void Main()
    {
        Library library = new Library();

        Book b1 = new Book("Programming", "Ali", 300);
        Book b2 = new Book("Design Patterns", "Elvin", 450);
        Book b3 = new Book("CSharp Basics", "Nurlan", 200);

        library.AddBook(b1);
        library.AddBook(b2);
        library.AddBook(b3);

        Console.WriteLine("=== All books ===");
        foreach (var book in library.Books)
        {
            Console.WriteLine(book);
        }

        Console.WriteLine("\n=== Search by Code ===");
        var found = library.FindBookByCode("PR1");
        Console.WriteLine(found);


        Console.WriteLine("\n=== Page range (200-400) ===");
        var rangeBooks = library.FindAllBooksByPageCountRange(200, 400);
        foreach (var book in rangeBooks)
        {
            Console.WriteLine(book);
        }


        Console.WriteLine("\n=== Deleting PR1 ===");
        library.RemoveBookByCode("PR1");

        foreach (var book in library.Books)
        {
            Console.WriteLine(book);
        }
    }


}