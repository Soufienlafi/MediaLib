using System.ComponentModel.DataAnnotations;

namespace MediaLib.Api.Models
{
    public class Auteur
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Prenom { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Biographie { get; set; }

        public ICollection<Livre> Livres { get; set; } = new List<Livre>();
    }
}
