using System.Security.Claims;
using MediaLib.Api.Services;
using MediaLib.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaLib.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpruntsController : ControllerBase
    {
        private readonly IEmpruntService _empruntService;

        public EmpruntsController(IEmpruntService empruntService)
        {
            _empruntService = empruntService;
        }

        [HttpPost]
        [Authorize(Policy = "PeutEmprunter")]
        public async Task<ActionResult<EmpruntDto>> Emprunter([FromBody] EmpruntCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.FindFirstValue("uid") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var result = await _empruntService.EmprunterAsync(userId, dto.LivreId);
            if (!result.Success)
            {
                if (result.Error.Contains("introuvable", StringComparison.OrdinalIgnoreCase))
                {
                    return NotFound(new { message = result.Error });
                }
                return Conflict(new { message = result.Error });
            }

            return Created(string.Empty, result.Emprunt);
        }

        [HttpGet("moi")]
        [Authorize(Policy = "PeutEmprunter")]
        public async Task<ActionResult<IEnumerable<EmpruntDto>>> MesEmprunts()
        {
            var userId = User.FindFirstValue("uid") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var result = await _empruntService.GetMesEmpruntsAsync(userId);
            return Ok(result);
        }

        [HttpPost("{id:int}/retour")]
        [Authorize(Policy = "PeutGererCatalogue")]
        public async Task<ActionResult<EmpruntDto>> Retourner(int id)
        {
            var result = await _empruntService.RetournerAsync(id);
            if (!result.Success)
            {
                if (result.Error.Contains("introuvable", StringComparison.OrdinalIgnoreCase))
                {
                    return NotFound(new { message = result.Error });
                }
                return Conflict(new { message = result.Error });
            }

            return Ok(result.Emprunt);
        }

        [HttpGet]
        [Authorize(Policy = "PeutGererCatalogue")]
        public async Task<ActionResult<IEnumerable<EmpruntDto>>> GetEmprunts([FromQuery] bool? enRetard)
        {
            var result = await _empruntService.GetEmpruntsAsync(enRetard);
            return Ok(result);
        }
    }
}
