namespace BibliotekaApi.Models
{
    public class Egzemplarz
    {
        public int Id { get; set; }
        public string StanKsiazki { get; set; }
        public bool CzyDostepna { get; set; }

        public int KsiazkaId { get; set; }
        public Ksiazka Ksiazka { get; set; }
    }
}
