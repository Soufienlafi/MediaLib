using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using MediaLib.Api.Data;
using MediaLib.Api.Helpers;
using MediaLib.Api.Models;
using MediaLib.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace MediaLib.Api.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<Utilisateur> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly AppDbContext _context;
        private readonly JwtSettings _jwt;

        public AuthService(
            UserManager<Utilisateur> userManager,
            RoleManager<IdentityRole> roleManager,
            AppDbContext context,
            IOptions<JwtSettings> jwt)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
            _jwt = jwt.Value;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            var existing = await _userManager.FindByEmailAsync(dto.Email);
            if (existing != null)
            {
                return new AuthResponseDto { Message = "Email deja utilise." };
            }

            if (!await _roleManager.RoleExistsAsync("Membre"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Membre"));
            }

            var user = new Utilisateur
            {
                UserName = dto.Email,
                Email = dto.Email,
                Nom = dto.Nom,
                Prenom = dto.Prenom,
                DateInscription = DateTime.UtcNow,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                return new AuthResponseDto { Message = string.Join(" ", result.Errors.Select(e => e.Description)) };
            }

            await _userManager.AddToRoleAsync(user, "Membre");

            return await GenerateAuthResponseAsync(user);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                return new AuthResponseDto { Message = "Email ou mot de passe incorrect." };
            }

            if (!user.IsActive)
            {
                return new AuthResponseDto { Message = "Compte desactive." };
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                return new AuthResponseDto { Message = "Compte verrouille. Reessayez plus tard." };
            }

            if (!await _userManager.CheckPasswordAsync(user, dto.Password))
            {
                await _userManager.AccessFailedAsync(user);
                if (await _userManager.IsLockedOutAsync(user))
                {
                    return new AuthResponseDto { Message = "Compte verrouille. Reessayez plus tard." };
                }
                return new AuthResponseDto { Message = "Email ou mot de passe incorrect." };
            }

            await _userManager.ResetAccessFailedCountAsync(user);
            return await GenerateAuthResponseAsync(user);
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(string token, string refreshToken)
        {
            var principal = GetPrincipalFromExpiredToken(token);
            if (principal == null)
            {
                return new AuthResponseDto { Message = "Token invalide." };
            }

            var userId = principal.FindFirstValue("uid") ?? principal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return new AuthResponseDto { Message = "Token invalide." };
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || !user.IsActive)
            {
                return new AuthResponseDto { Message = "Utilisateur invalide." };
            }

            var storedToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(r => r.Token == refreshToken && r.UtilisateurId == user.Id);

            if (storedToken == null || !storedToken.IsActive)
            {
                return new AuthResponseDto { Message = "Refresh token invalide." };
            }

            storedToken.RevokedOn = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return await GenerateAuthResponseAsync(user);
        }

        public async Task<bool> RevokeRefreshTokenAsync(string refreshToken)
        {
            var storedToken = await _context.RefreshTokens.FirstOrDefaultAsync(r => r.Token == refreshToken);
            if (storedToken == null || !storedToken.IsActive)
            {
                return false;
            }

            storedToken.RevokedOn = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<UserProfileDto?> GetProfileAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return null;
            }

            var roles = await _userManager.GetRolesAsync(user);
            return new UserProfileDto
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                Nom = user.Nom,
                Prenom = user.Prenom,
                DateInscription = user.DateInscription,
                Roles = roles.ToList()
            };
        }

        public async Task<bool> UpdateProfileAsync(string userId, UpdateProfileDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return false;
            }

            user.Nom = dto.Nom;
            user.Prenom = dto.Prenom;
            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        private async Task<AuthResponseDto> GenerateAuthResponseAsync(Utilisateur user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var jwtToken = await CreateJwtToken(user, roles);
            var tokenString = new JwtSecurityTokenHandler().WriteToken(jwtToken);

            var refreshToken = new RefreshToken
            {
                Token = GenerateRefreshToken(),
                ExpiresOn = DateTime.UtcNow.AddDays(_jwt.RefreshTokenDurationInDays),
                CreatedOn = DateTime.UtcNow,
                UtilisateurId = user.Id
            };

            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();

            return new AuthResponseDto
            {
                IsAuthenticated = true,
                Email = user.Email ?? string.Empty,
                Nom = user.Nom,
                Prenom = user.Prenom,
                Roles = roles.ToList(),
                Token = tokenString,
                TokenExpiresOn = jwtToken.ValidTo,
                RefreshToken = refreshToken.Token,
                RefreshTokenExpiresOn = refreshToken.ExpiresOn
            };
        }

        private async Task<JwtSecurityToken> CreateJwtToken(Utilisateur user, IList<string> roles)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);
            var roleClaims = roles.Select(role => new Claim("roles", role));

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new Claim("uid", user.Id)
            }
            .Union(userClaims)
            .Union(roleClaims);

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            return new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwt.DurationInMinutes),
                signingCredentials: creds);
        }

        private static string GenerateRefreshToken()
        {
            var bytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }

        private ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = true,
                ValidateIssuer = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key)),
                ValidateLifetime = false,
                ValidIssuer = _jwt.Issuer,
                ValidAudience = _jwt.Audience
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            try
            {
                var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);
                if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                    !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    return null;
                }

                return principal;
            }
            catch
            {
                return null;
            }
        }
    }
}
