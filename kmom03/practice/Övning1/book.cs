using System.Text;

namespace ovning1;

public class Book
{

    private string _title;

    private Author _author;
    private int _noOfPages;



public Book(string title, Author author, int numberOfPages)

{

    this._title = title;
    this._author = author;
    this._noOfPages = numberOfPages;

    

}

    public string GetTitle()
    {
        return this._title;
    }

    public Author GetAuthor()
    {
        return this._author;
    }

    public void SetAuthor(Author author)
    {
        this._author = author;
    }

    public int GetNumberOfPages()
    {
        return this._noOfPages;
    }
}


