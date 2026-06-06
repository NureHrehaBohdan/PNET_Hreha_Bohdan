using System.ComponentModel.DataAnnotations;
using Library.Model.Books;
using Library.Model.CopyStatuses;
using Library.Model.Issuances;

namespace Library.Model.BookCopies
{
    public class BookCopy
    {
        [Key]
        public int CopyID { get; set; }
        public int BookID { get; set; }
        public Book Book { get; set; }

        public int StatusID { get; set; }
        public CopyStatus Status { get; set; }

        public ICollection<Issuance> Issuances { get; set; }
    }
}