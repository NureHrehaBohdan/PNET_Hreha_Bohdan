using Library.Model.BookCopies;
using Library.Model.Books;
using Library.Model.CopyStatuses;
using Library.Model.Issuances;
using Library.Model.Readers;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
            : base(options)
        {}
        public DbSet<Book> Books { get; set; }
        public DbSet<BookCopy> BookCopies { get; set; }
        public DbSet<CopyStatus> CopyStatuses { get; set; }
        public DbSet<Reader> Readers { get; set; }
        public DbSet<Issuance> Issuances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
