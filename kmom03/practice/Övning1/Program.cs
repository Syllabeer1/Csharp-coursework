using System;
namespace ovning1;


public class Program

{
    public static void Main(string[] args)
    {
        Address address_author1 = new Address("Bokgatan 3", "Karlskrona");
        
        Console.WriteLine($"Address: {address_author1.GetStreet()}, {address_author1.GetCity()}");
        
        Author author1 = new Author("Sten Stensson", address_author1);
        
        Console.WriteLine($"Author's name: {author1.GetName()}");

        Book book1 = new Book("Dune", author1, 412);
        
        Console.WriteLine($"Author's address: {author1.GetAddress().GetStreet()}, {author1.GetAddress().GetCity()}");

        Console.WriteLine($"Author: {book1.GetAuthor().GetName()}");

        Console.WriteLine($"Number of pages of the book: {book1.GetNumberOfPages()}");
    }
}
