using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared
{
    public class EmpruntCreateDto
    {
        [Required]
        public int LivreId { get; set; }
    }
}
