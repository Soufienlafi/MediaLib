using System.ComponentModel.DataAnnotations;

namespace MediaLib.Api.Models
{
    public class Livre
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Titre { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string ISBN { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Resume { get; set; }

        public int AnneePublication { get; set; }

        public int NombreExemplaires { get; set; }

        public int NombreDisponibles { get; set; }

        [MaxLength(500)]
        public string? CouvertureUrl { get; set; }

        public int AuteurId { get; set; }
        public Auteur? Auteur { get; set; }

        public int CategorieId { get; set; }
        public Categorie? Categorie { get; set; }

        public ICollection<Emprunt> Emprunts { get; set; } = new List<Emprunt>();
    }
}
