using MediaLib.Api.Data;
using MediaLib.Api.Models;
using MediaLib.Shared;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Services
{
    public class LivreService : ILivreService
    {
        private readonly AppDbContext _context;

        public LivreService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<LivreDto>> GetLivresAsync(string? search, int? categorieId, string? sort, int page, int pageSize)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 50) pageSize = 50;

            var query = _context.Livres
                .Include(l => l.Auteur)
                .Include(l => l.Categorie)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(l =>
                    l.Titre.ToLower().Contains(s) ||
                    l.Auteur!.Nom.ToLower().Contains(s) ||
                    l.Auteur!.Prenom.ToLower().Contains(s));
            }

            if (categorieId.HasValue)
            {
                query = query.Where(l => l.CategorieId == categorieId.Value);
            }

            query = sort switch
            {
                "titre_desc" => query.OrderByDescending(l => l.Titre),
                "annee" => query.OrderBy(l => l.AnneePublication),
                "annee_desc" => query.OrderByDescending(l => l.AnneePublication),
                "disponibles" => query.OrderByDescending(l => l.NombreDisponibles),
                _ => query.OrderBy(l => l.Titre)
            };

            var total = await query.CountAsync();
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new LivreDto
                {
                    Id = l.Id,
                    Titre = l.Titre,
                    ISBN = l.ISBN,
                    Resume = l.Resume,
                    AnneePublication = l.AnneePublication,
                    NombreExemplaires = l.NombreExemplaires,
                    NombreDisponibles = l.NombreDisponibles,
                    CouvertureUrl = l.CouvertureUrl,
                    AuteurId = l.AuteurId,
                    AuteurNom = (l.Auteur!.Prenom + " " + l.Auteur!.Nom),
                    CategorieId = l.CategorieId,
                    CategorieLibelle = l.Categorie!.Libelle
                })
                .ToListAsync();

            return new PagedResult<LivreDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<LivreDetailDto?> GetLivreAsync(int id)
        {
            return await _context.Livres
                .Include(l => l.Auteur)
                .Include(l => l.Categorie)
                .Where(l => l.Id == id)
                .Select(l => new LivreDetailDto
                {
                    Id = l.Id,
                    Titre = l.Titre,
                    ISBN = l.ISBN,
                    Resume = l.Resume,
                    AnneePublication = l.AnneePublication,
                    NombreExemplaires = l.NombreExemplaires,
                    NombreDisponibles = l.NombreDisponibles,
                    CouvertureUrl = l.CouvertureUrl,
                    AuteurId = l.AuteurId,
                    AuteurNom = l.Auteur!.Nom,
                    AuteurPrenom = l.Auteur!.Prenom,
                    CategorieId = l.CategorieId,
                    CategorieLibelle = l.Categorie!.Libelle
                })
                .FirstOrDefaultAsync();
        }

        public async Task<(bool Success, string Error, LivreDto? Livre)> CreateLivreAsync(LivreFormDto dto)
        {
            var isbnError = ValidateIsbn(dto.ISBN);
            if (isbnError != null)
            {
                return (false, isbnError, null);
            }

            var normalizedIsbn = NormalizeIsbn(dto.ISBN);

            if (await _context.Livres.AnyAsync(l => l.ISBN == normalizedIsbn))
            {
                return (false, "Cet ISBN existe deja.", null);
            }

            if (!await _context.Auteurs.AnyAsync(a => a.Id == dto.AuteurId))
            {
                return (false, "Auteur introuvable.", null);
            }

            if (!await _context.Categories.AnyAsync(c => c.Id == dto.CategorieId))
            {
                return (false, "Categorie introuvable.", null);
            }

            if (dto.NombreDisponibles > dto.NombreExemplaires)
            {
                return (false, "Le nombre disponible ne peut pas depasser le nombre d'exemplaires.", null);
            }

            var livre = new Livre
            {
                Titre = dto.Titre.Trim(),
                ISBN = normalizedIsbn,
                Resume = dto.Resume?.Trim(),
                AnneePublication = dto.AnneePublication,
                NombreExemplaires = dto.NombreExemplaires,
                NombreDisponibles = dto.NombreDisponibles,
                CouvertureUrl = dto.CouvertureUrl?.Trim(),
                AuteurId = dto.AuteurId,
                CategorieId = dto.CategorieId
            };

            _context.Livres.Add(livre);
            await _context.SaveChangesAsync();

            var created = await GetLivreAsync(livre.Id);
            return (true, string.Empty, new LivreDto
            {
                Id = livre.Id,
                Titre = livre.Titre,
                ISBN = livre.ISBN,
                Resume = livre.Resume,
                AnneePublication = livre.AnneePublication,
                NombreExemplaires = livre.NombreExemplaires,
                NombreDisponibles = livre.NombreDisponibles,
                CouvertureUrl = livre.CouvertureUrl,
                AuteurId = livre.AuteurId,
                AuteurNom = created != null ? (created.AuteurPrenom + " " + created.AuteurNom) : string.Empty,
                CategorieId = livre.CategorieId,
                CategorieLibelle = created?.CategorieLibelle ?? string.Empty
            });
        }

        public async Task<(bool Success, string Error, LivreDto? Livre)> UpdateLivreAsync(int id, LivreFormDto dto)
        {
            var livre = await _context.Livres.FindAsync(id);
            if (livre == null)
            {
                return (false, "Livre introuvable.", null);
            }

            var isbnError = ValidateIsbn(dto.ISBN);
            if (isbnError != null)
            {
                return (false, isbnError, null);
            }

            var normalizedIsbn = NormalizeIsbn(dto.ISBN);
            if (await _context.Livres.AnyAsync(l => l.ISBN == normalizedIsbn && l.Id != id))
            {
                return (false, "Cet ISBN existe deja.", null);
            }

            if (!await _context.Auteurs.AnyAsync(a => a.Id == dto.AuteurId))
            {
                return (false, "Auteur introuvable.", null);
            }

            if (!await _context.Categories.AnyAsync(c => c.Id == dto.CategorieId))
            {
                return (false, "Categorie introuvable.", null);
            }

            if (dto.NombreDisponibles > dto.NombreExemplaires)
            {
                return (false, "Le nombre disponible ne peut pas depasser le nombre d'exemplaires.", null);
            }

            var empruntsEnCours = await _context.Emprunts.CountAsync(e => e.LivreId == id && e.DateRetourEffective == null);
            var minDisponibles = 0;
            var maxDisponibles = dto.NombreExemplaires - empruntsEnCours;
            if (dto.NombreDisponibles < minDisponibles || dto.NombreDisponibles > maxDisponibles)
            {
                return (false, "Le nombre disponible est incoherent avec les emprunts en cours.", null);
            }

            livre.Titre = dto.Titre.Trim();
            livre.ISBN = normalizedIsbn;
            livre.Resume = dto.Resume?.Trim();
            livre.AnneePublication = dto.AnneePublication;
            livre.NombreExemplaires = dto.NombreExemplaires;
            livre.NombreDisponibles = dto.NombreDisponibles;
            livre.CouvertureUrl = dto.CouvertureUrl?.Trim();
            livre.AuteurId = dto.AuteurId;
            livre.CategorieId = dto.CategorieId;

            await _context.SaveChangesAsync();

            var updated = await GetLivreAsync(livre.Id);
            return (true, string.Empty, new LivreDto
            {
                Id = livre.Id,
                Titre = livre.Titre,
                ISBN = livre.ISBN,
                Resume = livre.Resume,
                AnneePublication = livre.AnneePublication,
                NombreExemplaires = livre.NombreExemplaires,
                NombreDisponibles = livre.NombreDisponibles,
                CouvertureUrl = livre.CouvertureUrl,
                AuteurId = livre.AuteurId,
                AuteurNom = updated != null ? (updated.AuteurPrenom + " " + updated.AuteurNom) : string.Empty,
                CategorieId = livre.CategorieId,
                CategorieLibelle = updated?.CategorieLibelle ?? string.Empty
            });
        }

        public async Task<(bool Success, string Error)> DeleteLivreAsync(int id)
        {
            var livre = await _context.Livres
                .Include(l => l.Emprunts)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (livre == null)
            {
                return (false, "Livre introuvable.");
            }

            if (livre.Emprunts.Any(e => e.DateRetourEffective == null))
            {
                return (false, "Impossible de supprimer un livre avec des emprunts en cours.");
            }

            _context.Livres.Remove(livre);
            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }

        private static string NormalizeIsbn(string isbn)
        {
            return isbn.Replace("-", string.Empty).Replace(" ", string.Empty).Trim();
        }

        private static string? ValidateIsbn(string isbn)
        {
            var normalized = NormalizeIsbn(isbn);
            if (normalized.Length != 10 && normalized.Length != 13)
            {
                return "L'ISBN doit contenir 10 ou 13 caracteres.";
            }

            if (!normalized.All(char.IsLetterOrDigit))
            {
                return "L'ISBN est invalide.";
            }

            return null;
        }
    }
}
