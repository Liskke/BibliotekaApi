using BibliotekaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BibliotekaApi.Data
{
    public class BibliotekaContext : DbContext
    {
        public BibliotekaContext(DbContextOptions<BibliotekaContext> opcje) : base(opcje) { }

        public DbSet<Autor> Autorzy { get; set; }
        public DbSet<Ksiazka> Ksiazki { get; set; }
        public DbSet<Egzemplarz> Egzemplarze { get; set; }
    }
}
