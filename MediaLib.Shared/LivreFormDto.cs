using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared
{
    public class LivreFormDto
    {
        [Required]
        [MaxLength(200)]
        public string Titre { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string ISBN { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Resume { get; set; }

        [Range(1000, 2100)]
        public int AnneePublication { get; set; }

        [Range(0, 10000)]
        public int NombreExemplaires { get; set; }

        [Range(0, 10000)]
        public int NombreDisponibles { get; set; }

        [MaxLength(500)]
        public string? CouvertureUrl { get; set; }

        [Required]
        public int AuteurId { get; set; }

        [Required]
        public int CategorieId { get; set; }
    }
}
