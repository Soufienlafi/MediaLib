using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared
{
    public class CategorieFormDto
    {
        [Required]
        [MaxLength(100)]
        public string Libelle { get; set; } = string.Empty;
    }
}
