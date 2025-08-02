namespace PRELIM_A2_BSIT31A1_IAN_CORPUZ.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public Author Author { get; set; } 
        public DateTime? DateLastReturned { get; set; } 
        public bool IsAvailable { get; set; }
    }
}
