using System.Collections.Generic;

namespace PRELIM_A2_31A2_Jose_Ranarion.Models
{
    public class Library
    {
        public int LibraryId { get; set; }
        public string Location { get; set; }
        public List<Book> ListOfBooks { get; set; } = new List<Book>();
    }
}
