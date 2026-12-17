using System.Text;

namespace BookProject;

public class Book
{

    private string _title;

    private string _author;
    private int _noOfPages;



public Book(string title, string author, int numberOfPages)

{

    this._title = title;
    this._author = author;
    this._noOfPages = numberOfPages;

    

}

    public string GetTitle()
    {
        return this._title;
    }

    public string GetAuthor()
    {
        return this._author;
    }

    public void SetAuthor(string author)
    {
        this._author = author;
    }

    public int GetNumberOfPages()
    {
        return this._noOfPages;
    }
}


