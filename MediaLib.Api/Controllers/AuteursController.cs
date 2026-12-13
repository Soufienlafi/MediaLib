using MediaLib.Api.Data;
using MediaLib.Api.Models;
using MediaLib.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuteursController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuteursController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<AuteurDto>>> GetAuteurs()
        {
            var auteurs = await _context.Auteurs
                .OrderBy(a => a.Nom)
                .ThenBy(a => a.Prenom)
                .Select(a => new AuteurDto
                {
                    Id = a.Id,
                    Nom = a.Nom,
                    Prenom = a.Prenom,
                    Biographie = a.Biographie
                })
                .ToListAsync();

            return Ok(auteurs);
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<AuteurDto>> GetAuteur(int id)
        {
            var auteur = await _context.Auteurs.FindAsync(id);
            if (auteur == null)
            {
                return NotFound();
            }

            return Ok(new AuteurDto
            {
                Id = auteur.Id,
                Nom = auteur.Nom,
                Prenom = auteur.Prenom,
                Biographie = auteur.Biographie
            });
        }

        [HttpPost]
        [Authorize(Policy = "PeutGererCatalogue")]
        public async Task<ActionResult<AuteurDto>> CreateAuteur([FromBody] AuteurFormDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var auteur = new Auteur
            {
                Nom = dto.Nom.Trim(),
                Prenom = dto.Prenom.Trim(),
                Biographie = dto.Biographie?.Trim()
            };

            _context.Auteurs.Add(auteur);
            await _context.SaveChangesAsync();

            var result = new AuteurDto
            {
                Id = auteur.Id,
                Nom = auteur.Nom,
                Prenom = auteur.Prenom,
                Biographie = auteur.Biographie
            };

            return CreatedAtAction(nameof(GetAuteur), new { id = auteur.Id }, result);
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "PeutGererCatalogue")]
        public async Task<ActionResult<AuteurDto>> UpdateAuteur(int id, [FromBody] AuteurFormDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var auteur = await _context.Auteurs.FindAsync(id);
            if (auteur == null)
            {
                return NotFound();
            }

            auteur.Nom = dto.Nom.Trim();
            auteur.Prenom = dto.Prenom.Trim();
            auteur.Biographie = dto.Biographie?.Trim();
            await _context.SaveChangesAsync();

            return Ok(new AuteurDto
            {
                Id = auteur.Id,
                Nom = auteur.Nom,
                Prenom = auteur.Prenom,
                Biographie = auteur.Biographie
            });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "PeutGererCatalogue")]
        public async Task<IActionResult> DeleteAuteur(int id)
        {
            var auteur = await _context.Auteurs.Include(a => a.Livres).FirstOrDefaultAsync(a => a.Id == id);
            if (auteur == null)
            {
                return NotFound();
            }

            if (auteur.Livres.Any())
            {
                return Conflict(new { message = "Impossible de supprimer un auteur lie a des livres." });
            }

            _context.Auteurs.Remove(auteur);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
