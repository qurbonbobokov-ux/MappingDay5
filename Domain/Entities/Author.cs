namespace Domain.Entities;

public class Author
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;

    public List<Book> Books { get; set; } = new();
}