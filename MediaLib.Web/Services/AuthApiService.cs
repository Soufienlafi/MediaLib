using System.Net.Http.Headers;
using System.Net.Http.Json;
using MediaLib.Shared;
using MediaLib.Web.Auth;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace MediaLib.Web.Services
{
    public class AuthApiService : IAuthApiService
    {
        private readonly ApiClient _api;
        private readonly IJSRuntime _jsRuntime;
        private readonly AuthenticationStateProvider _authStateProvider;

        public AuthApiService(ApiClient api, IJSRuntime jsRuntime, AuthenticationStateProvider authStateProvider)
        {
            _api = api;
            _jsRuntime = jsRuntime;
            _authStateProvider = authStateProvider;
        }

        public async Task<AuthResponseDto> Login(LoginDto dto)
        {
            var response = await _api.Http.PostAsJsonAsync("api/auth/connexion", dto);
            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            if (result != null && result.IsAuthenticated)
            {
                await SetSession(result);
            }
            return result ?? new AuthResponseDto { Message = "Erreur de connexion." };
        }

        public async Task<AuthResponseDto> Register(RegisterDto dto)
        {
            var response = await _api.Http.PostAsJsonAsync("api/auth/inscription", dto);
            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            if (result != null && result.IsAuthenticated)
            {
                await SetSession(result);
            }
            return result ?? new AuthResponseDto { Message = "Erreur d'inscription." };
        }

        public async Task<bool> Refresh()
        {
            return await _api.TryRefresh();
        }

        public async Task Logout()
        {
            var token = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", "authToken");
            var refreshToken = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", "refreshToken");
            if (!string.IsNullOrWhiteSpace(refreshToken))
            {
                try
                {
                    var request = new HttpRequestMessage(HttpMethod.Post, "api/auth/deconnexion");
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    request.Content = JsonContent.Create(new RefreshRequestDto
                    {
                        Token = token ?? string.Empty,
                        RefreshToken = refreshToken
                    });
                    await _api.Http.SendAsync(request);
                }
                catch
                {
                }
            }

            await _api.ClearSession();
        }

        public async Task<UserProfileDto?> GetProfile()
        {
            var response = await _api.GetAsync("api/auth/moi");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<UserProfileDto>();
        }

        public async Task<bool> UpdateProfile(UpdateProfileDto dto)
        {
            var response = await _api.PutAsync("api/auth/moi", dto);
            return response.IsSuccessStatusCode;
        }

        private async Task SetSession(AuthResponseDto result)
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "authToken", result.Token);
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "refreshToken", result.RefreshToken);
            _api.Http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.Token);
            ((JwtAuthenticationStateProvider)_authStateProvider).NotifyUserAuthentication(result.Token);
        }
    }
}
