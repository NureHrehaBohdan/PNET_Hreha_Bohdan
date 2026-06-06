using Library.Model.BookCopies;
using Library.Model.Readers;
using System.Reflection.PortableExecutable;

namespace Library.Model.Issuances
{
    public class Issuance
    {
        public int IssuanceID { get; set; }

        public int CopyID { get; set; }
        public BookCopy Copy { get; set; }

        public int ReaderID { get; set; }
        public Reader Reader { get; set; }

        public DateTime IssuanceDate { get; set; }

        public DateTime? ReturnDate { get; set; }
    }
}