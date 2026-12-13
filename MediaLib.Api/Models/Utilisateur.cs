using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace MediaLib.Api.Models
{
    public class Utilisateur : IdentityUser
    {
        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Prenom { get; set; } = string.Empty;

        public DateTime DateInscription { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        public List<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
