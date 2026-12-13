using System.Security.Claims;
using MediaLib.Api.Services;
using MediaLib.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace MediaLib.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [EnableRateLimiting("auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("inscription")]
        public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authService.RegisterAsync(dto);
            if (!result.IsAuthenticated)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("connexion")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authService.LoginAsync(dto);
            if (!result.IsAuthenticated)
            {
                if (result.Message.Contains("verrouille", StringComparison.OrdinalIgnoreCase))
                {
                    return Unauthorized(result);
                }
                return Unauthorized(result);
            }

            return Ok(result);
        }

        [HttpPost("refresh")]
        public async Task<ActionResult<AuthResponseDto>> Refresh([FromBody] RefreshRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authService.RefreshTokenAsync(dto.Token, dto.RefreshToken);
            if (!result.IsAuthenticated)
            {
                return Unauthorized(result);
            }

            return Ok(result);
        }

        [HttpPost("deconnexion")]
        public async Task<IActionResult> Logout([FromBody] RefreshRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RefreshToken))
            {
                return BadRequest(new { message = "Refresh token requis." });
            }

            var revoked = await _authService.RevokeRefreshTokenAsync(dto.RefreshToken);
            if (!revoked)
            {
                return NotFound(new { message = "Refresh token introuvable." });
            }

            return NoContent();
        }

        [Authorize]
        [HttpGet("moi")]
        public async Task<ActionResult<UserProfileDto>> Me()
        {
            var userId = User.FindFirstValue("uid") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var profile = await _authService.GetProfileAsync(userId);
            if (profile == null)
            {
                return NotFound();
            }

            return Ok(profile);
        }

        [Authorize]
        [HttpPut("moi")]
        public async Task<IActionResult> UpdateMe([FromBody] UpdateProfileDto dto)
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

            var updated = await _authService.UpdateProfileAsync(userId, dto);
            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
