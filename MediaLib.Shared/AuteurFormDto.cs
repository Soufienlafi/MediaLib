using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared
{
    public class AuteurFormDto
    {
        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Prenom { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Biographie { get; set; }
    }
}
