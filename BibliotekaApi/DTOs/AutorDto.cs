using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BibliotekaApi.DTOs
{
    public class AutorDto
    {
        public int Id { get; set; }

        [JsonPropertyName("first_name")]
        public string FirstName { get; set; }

        [JsonPropertyName("last_name")]
        public string LastName { get; set; }
    }

    public class UtworzAutorDto
    {
        [Required]
        [MinLength(1)]
        [JsonPropertyName("first_name")]
        public string FirstName { get; set; }

        [Required]
        [MinLength(1)]
        [JsonPropertyName("last_name")]
        public string LastName { get; set; }
    }
}