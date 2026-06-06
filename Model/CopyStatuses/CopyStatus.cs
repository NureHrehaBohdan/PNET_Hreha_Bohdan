using Library.Model.BookCopies;
using System.ComponentModel.DataAnnotations;

namespace Library.Model.CopyStatuses
{
    public class CopyStatus
    {
        [Key]
        public int StatusID { get; set; }

        public string Name { get; set; }

        public ICollection<BookCopy> BookCopies { get; set; }
    }
}