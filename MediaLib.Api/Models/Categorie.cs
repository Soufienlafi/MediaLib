using System.ComponentModel.DataAnnotations;

namespace MediaLib.Api.Models
{
    public class Categorie
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Libelle { get; set; } = string.Empty;

        public ICollection<Livre> Livres { get; set; } = new List<Livre>();
    }
}
