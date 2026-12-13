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
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<CategorieDto>>> GetCategories()
        {
            var categories = await _context.Categories
                .OrderBy(c => c.Libelle)
                .Select(c => new CategorieDto
                {
                    Id = c.Id,
                    Libelle = c.Libelle
                })
                .ToListAsync();

            return Ok(categories);
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<CategorieDto>> GetCategorie(int id)
        {
            var categorie = await _context.Categories.FindAsync(id);
            if (categorie == null)
            {
                return NotFound();
            }

            return Ok(new CategorieDto { Id = categorie.Id, Libelle = categorie.Libelle });
        }

        [HttpPost]
        [Authorize(Policy = "PeutGererCatalogue")]
        public async Task<ActionResult<CategorieDto>> CreateCategorie([FromBody] CategorieFormDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var categorie = new Categorie { Libelle = dto.Libelle.Trim() };
            _context.Categories.Add(categorie);
            await _context.SaveChangesAsync();

            var result = new CategorieDto { Id = categorie.Id, Libelle = categorie.Libelle };
            return CreatedAtAction(nameof(GetCategorie), new { id = categorie.Id }, result);
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "PeutGererCatalogue")]
        public async Task<ActionResult<CategorieDto>> UpdateCategorie(int id, [FromBody] CategorieFormDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var categorie = await _context.Categories.FindAsync(id);
            if (categorie == null)
            {
                return NotFound();
            }

            categorie.Libelle = dto.Libelle.Trim();
            await _context.SaveChangesAsync();

            return Ok(new CategorieDto { Id = categorie.Id, Libelle = categorie.Libelle });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "PeutGererCatalogue")]
        public async Task<IActionResult> DeleteCategorie(int id)
        {
            var categorie = await _context.Categories.Include(c => c.Livres).FirstOrDefaultAsync(c => c.Id == id);
            if (categorie == null)
            {
                return NotFound();
            }

            if (categorie.Livres.Any())
            {
                return Conflict(new { message = "Impossible de supprimer une categorie liee a des livres." });
            }

            _context.Categories.Remove(categorie);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
