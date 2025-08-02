namespace PRELIM_A2_BSIT31A1_IAN_CORPUZ.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<Book> BorrowedBooks { get; set; } = new List<Book>();
    }
}