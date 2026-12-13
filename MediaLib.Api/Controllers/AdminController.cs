using MediaLib.Api.Models;
using MediaLib.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "EstAdmin")]
    public class AdminController : ControllerBase
    {
        private readonly UserManager<Utilisateur> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(UserManager<Utilisateur> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpGet("utilisateurs")]
        public async Task<ActionResult<IEnumerable<UserAdminDto>>> GetUsers()
        {
            var users = await _userManager.Users.OrderBy(u => u.Nom).ThenBy(u => u.Prenom).ToListAsync();
            var result = new List<UserAdminDto>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                result.Add(new UserAdminDto
                {
                    Id = user.Id,
                    Email = user.Email ?? string.Empty,
                    Nom = user.Nom,
                    Prenom = user.Prenom,
                    IsActive = user.IsActive,
                    Roles = roles.ToList()
                });
            }

            return Ok(result);
        }

        [HttpPut("utilisateurs/{id}/role")]
        public async Task<IActionResult> UpdateRole(string id, [FromBody] RoleUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            if (!await _roleManager.RoleExistsAsync(dto.Role))
            {
                return BadRequest(new { message = "Role invalide." });
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, dto.Role);

            return NoContent();
        }

        [HttpPut("utilisateurs/{id}/activation")]
        public async Task<IActionResult> SetActivation(string id, [FromBody] bool isActive)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            user.IsActive = isActive;
            await _userManager.UpdateAsync(user);
            return NoContent();
        }
    }
}
