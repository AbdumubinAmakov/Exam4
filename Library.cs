namespace Task6;

public class Library:ILbrary
{
    List<Book> books = new List<Book>();

    public void AddBook(Book book)
    {
        books.Add(book);
    }

    public void DileteBook(Book book)
    {
        books.Remove(book);
    }

    public List<Book> DisplayBooks()
    {
        return books;
    }

    public List<Book> SearchByAuthor()
    {
        return books;
    }

    public List<Book> SearchByTitle()
    {
        return books;
    }

    public List<Book> UpdateBook()
    {
        throw new NotImplementedException();
    }
    

}
