namespace PRELIM_A2_31A2_Jose_Ranarion.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }

        public List<Book> BorrowedBooks { get; set; } = new List<Book>();
    }
}