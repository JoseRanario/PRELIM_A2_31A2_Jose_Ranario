using System;

namespace PRELIM_A2_31A2_Jose_Ranarion.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public string Genre { get; set; }

        // Manual author name input
        public string AuthorName { get; set; }

        public int AuthorId { get; set; }      // optional, keep if needed
        public Author Author { get; set; }     // optional, keep if needed

        public bool IsBorrowed { get; set; } = false;
        public string BorrowerName { get; set; }
        public DateTime? DateBorrowed { get; set; }
        public DateTime? DateReturned { get; set; }
    }
}
