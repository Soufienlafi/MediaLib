using MediaLib.Api.Data;
using MediaLib.Api.Models;
using MediaLib.Shared;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Services
{
    public class EmpruntService : IEmpruntService
    {
        private readonly AppDbContext _context;

        public EmpruntService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(bool Success, string Error, EmpruntDto? Emprunt)> EmprunterAsync(string userId, int livreId)
        {
            var livre = await _context.Livres.FirstOrDefaultAsync(l => l.Id == livreId);
            if (livre == null)
            {
                return (false, "Livre introuvable.", null);
            }

            if (livre.NombreDisponibles <= 0)
            {
                return (false, "Aucun exemplaire disponible.", null);
            }

            var actifs = await _context.Emprunts.CountAsync(e => e.UtilisateurId == userId && e.DateRetourEffective == null);
            if (actifs >= 5)
            {
                return (false, "Vous avez deja 5 emprunts en cours.", null);
            }

            var dejaEmprunte = await _context.Emprunts.AnyAsync(e => e.UtilisateurId == userId && e.LivreId == livreId && e.DateRetourEffective == null);
            if (dejaEmprunte)
            {
                return (false, "Vous avez deja emprunte ce livre.", null);
            }

            var emprunt = new Emprunt
            {
                LivreId = livreId,
                UtilisateurId = userId,
                DateEmprunt = DateTime.UtcNow,
                DateRetourPrevue = DateTime.UtcNow.AddDays(21)
            };

            livre.NombreDisponibles -= 1;
            _context.Emprunts.Add(emprunt);
            await _context.SaveChangesAsync();

            var created = await _context.Emprunts
                .Include(e => e.Livre)
                .Include(e => e.Utilisateur)
                .FirstAsync(e => e.Id == emprunt.Id);

            return (true, string.Empty, MapEmprunt(created));
        }

        public async Task<List<EmpruntDto>> GetMesEmpruntsAsync(string userId)
        {
            var emprunts = await _context.Emprunts
                .Include(e => e.Livre)
                .Include(e => e.Utilisateur)
                .Where(e => e.UtilisateurId == userId)
                .OrderByDescending(e => e.DateEmprunt)
                .ToListAsync();

            return emprunts.Select(MapEmprunt).ToList();
        }

        public async Task<(bool Success, string Error, EmpruntDto? Emprunt)> RetournerAsync(int empruntId)
        {
            var emprunt = await _context.Emprunts
                .Include(e => e.Livre)
                .Include(e => e.Utilisateur)
                .FirstOrDefaultAsync(e => e.Id == empruntId);

            if (emprunt == null)
            {
                return (false, "Emprunt introuvable.", null);
            }

            if (emprunt.DateRetourEffective != null)
            {
                return (false, "Cet emprunt a deja ete retourne.", null);
            }

            emprunt.DateRetourEffective = DateTime.UtcNow;
            emprunt.Livre!.NombreDisponibles += 1;
            await _context.SaveChangesAsync();

            return (true, string.Empty, MapEmprunt(emprunt));
        }

        public async Task<List<EmpruntDto>> GetEmpruntsAsync(bool? enRetard)
        {
            var query = _context.Emprunts
                .Include(e => e.Livre)
                .Include(e => e.Utilisateur)
                .AsQueryable();

            if (enRetard == true)
            {
                var now = DateTime.UtcNow;
                query = query.Where(e => e.DateRetourEffective == null && e.DateRetourPrevue < now);
            }

            var emprunts = await query.OrderByDescending(e => e.DateEmprunt).ToListAsync();
            return emprunts.Select(MapEmprunt).ToList();
        }

        private static EmpruntDto MapEmprunt(Emprunt e)
        {
            var enRetard = e.DateRetourEffective == null && e.DateRetourPrevue < DateTime.UtcNow;
            return new EmpruntDto
            {
                Id = e.Id,
                LivreId = e.LivreId,
                LivreTitre = e.Livre?.Titre ?? string.Empty,
                UtilisateurId = e.UtilisateurId,
                UtilisateurNom = e.Utilisateur != null ? (e.Utilisateur.Prenom + " " + e.Utilisateur.Nom) : string.Empty,
                DateEmprunt = e.DateEmprunt,
                DateRetourPrevue = e.DateRetourPrevue,
                DateRetourEffective = e.DateRetourEffective,
                EnRetard = enRetard
            };
        }
    }
}
