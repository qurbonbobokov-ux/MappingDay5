public class BorrowRecordDto
{
    public int Id { get; set; }
    public string MemberName { get; set; } = null!;
    public string BookTitle { get; set; } = null!;
    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }
}