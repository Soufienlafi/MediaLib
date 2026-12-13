using MediaLib.Shared;

namespace MediaLib.Web.Services
{
    public interface IAuthApiService
    {
        Task<AuthResponseDto> Login(LoginDto dto);
        Task<AuthResponseDto> Register(RegisterDto dto);
        Task<bool> Refresh();
        Task Logout();
        Task<UserProfileDto?> GetProfile();
        Task<bool> UpdateProfile(UpdateProfileDto dto);
    }
}
