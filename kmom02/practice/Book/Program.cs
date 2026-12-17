using BookProject;

Book book = new Book("Dune", "Frank Herbert", 412);

Console.WriteLine($"Title: {book.GetTitle()}");
Console.WriteLine($"Author: {book.GetAuthor()}");
Console.WriteLine($"Pages: {book.GetNumberOfPages()}");

book.SetAuthor("Ernest Hemingway");
Console.WriteLine($"Author: {book.GetAuthor()}");



