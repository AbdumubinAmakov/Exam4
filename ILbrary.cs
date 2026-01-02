namespace Task6;

public interface ILbrary
{
    public void AddBook(Book book);
    public void DileteBook(Book book);
    public List<Book> DisplayBooks();
    public List<Book> UpdateBook();

    public List<Book> SearchByTitle();

    public List<Book> SearchByAuthor();

    
}



