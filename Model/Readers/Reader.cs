using Library.Model.Issuances;

namespace Library.Model.Readers
{
    public class Reader
    {
        public int ReaderID { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string Email { get; set; }

        public ICollection<Issuance> Issuances { get; set; }
    }
}