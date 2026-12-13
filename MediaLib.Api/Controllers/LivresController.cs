using MediaLib.Api.Services;
using MediaLib.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaLib.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LivresController : ControllerBase
    {
        private readonly ILivreService _livreService;

        public LivresController(ILivreService livreService)
        {
            _livreService = livreService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<PagedResult<LivreDto>>> GetLivres(
            [FromQuery] string? search,
            [FromQuery] int? categorieId,
            [FromQuery] string? sort,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _livreService.GetLivresAsync(search, categorieId, sort, page, pageSize);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<LivreDetailDto>> GetLivre(int id)
        {
            var livre = await _livreService.GetLivreAsync(id);
            if (livre == null)
            {
                return NotFound();
            }

            return Ok(livre);
        }

        [HttpPost]
        [Authorize(Policy = "PeutGererCatalogue")]
        public async Task<ActionResult<LivreDto>> CreateLivre([FromBody] LivreFormDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _livreService.CreateLivreAsync(dto);
            if (!result.Success)
            {
                if (result.Error.Contains("existe deja", StringComparison.OrdinalIgnoreCase))
                {
                    return Conflict(new { message = result.Error });
                }
                return BadRequest(new { message = result.Error });
            }

            return CreatedAtAction(nameof(GetLivre), new { id = result.Livre!.Id }, result.Livre);
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "PeutGererCatalogue")]
        public async Task<ActionResult<LivreDto>> UpdateLivre(int id, [FromBody] LivreFormDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _livreService.UpdateLivreAsync(id, dto);
            if (!result.Success)
            {
                if (result.Error.Contains("introuvable", StringComparison.OrdinalIgnoreCase))
                {
                    return NotFound(new { message = result.Error });
                }
                if (result.Error.Contains("existe deja", StringComparison.OrdinalIgnoreCase))
                {
                    return Conflict(new { message = result.Error });
                }
                return BadRequest(new { message = result.Error });
            }

            return Ok(result.Livre);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "PeutGererCatalogue")]
        public async Task<IActionResult> DeleteLivre(int id)
        {
            var result = await _livreService.DeleteLivreAsync(id);
            if (!result.Success)
            {
                if (result.Error.Contains("introuvable", StringComparison.OrdinalIgnoreCase))
                {
                    return NotFound(new { message = result.Error });
                }
                return Conflict(new { message = result.Error });
            }

            return NoContent();
        }
    }
}
