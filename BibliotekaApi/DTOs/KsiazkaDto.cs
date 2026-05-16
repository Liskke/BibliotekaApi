using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BibliotekaApi.DTOs
{
    public class KsiazkaDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public AutorDto Author { get; set; }
    }

    public class UtworzKsiazkaDto
    {
        [Required]
        [MinLength(1)]
        [JsonPropertyName("title")]
        public string Title { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        [JsonPropertyName("year")]
        public int Year { get; set; }

        [Required]
        [JsonPropertyName("authorId")]
        public int AuthorId { get; set; }
    }
}