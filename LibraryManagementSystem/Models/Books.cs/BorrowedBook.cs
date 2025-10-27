public class BorrowedBook
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int MemberId { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public bool IsReturned => ReturnDate.HasValue;

    public BorrowedBook(int id, int bookId, int memberId)
    {
        Id = id;
        BookId = bookId;
        MemberId = memberId;
        BorrowDate = DateTime.Now;
    }
}