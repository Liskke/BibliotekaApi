using System.ComponentModel.DataAnnotations;

namespace BibliotekaApi.DTOs
{
    public class EgzemplarzDto
    {
        public int Id { get; set; }
        public string StanKsiazki { get; set; }
        public bool CzyDostepna { get; set; }
        public int KsiazkaId { get; set; }
    }

    public class UtworzEgzemplarzDto
    {
        [Required]
        public string StanKsiazki { get; set; }
        [Required]
        public bool CzyDostepna { get; set; }
        [Required]
        public int KsiazkaId { get; set; }
    }
}
