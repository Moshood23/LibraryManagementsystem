public class Member
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public DateTime MembershipDate { get; set; }
    public List<BorrowedBook> BorrowedBooks { get; set; } = new List<BorrowedBook>();

    public Member(int id, string name, string email)
    {
        Id = id;
        Name = name;
        Email = email;
        MembershipDate = DateTime.Now;
    }
}

