namespace Domain.Entities;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public int PublishedYear { get; set; }
    public bool IsAvailable { get; set; } = true;

    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;

    public List<Category> Categories { get; set; } = new();
    public List<BorrowRecord> BorrowRecords { get; set; } = new();
}