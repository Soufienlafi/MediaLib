using System.Net.Http.Headers;
using System.Net.Http.Json;
using MediaLib.Shared;
using MediaLib.Web.Auth;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace MediaLib.Web.Services
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly IJSRuntime _jsRuntime;
        private readonly AuthenticationStateProvider _authStateProvider;

        public ApiClient(HttpClient httpClient, IJSRuntime jsRuntime, AuthenticationStateProvider authStateProvider)
        {
            _httpClient = httpClient;
            _jsRuntime = jsRuntime;
            _authStateProvider = authStateProvider;
        }

        public async Task<HttpResponseMessage> GetAsync(string url)
        {
            await AttachToken();
            var response = await _httpClient.GetAsync(url);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized && await TryRefresh())
            {
                response = await _httpClient.GetAsync(url);
            }
            return response;
        }

        public async Task<HttpResponseMessage> PostAsync<T>(string url, T value)
        {
            await AttachToken();
            var response = await _httpClient.PostAsJsonAsync(url, value);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized && await TryRefresh())
            {
                response = await _httpClient.PostAsJsonAsync(url, value);
            }
            return response;
        }

        public async Task<HttpResponseMessage> PutAsync<T>(string url, T value)
        {
            await AttachToken();
            var response = await _httpClient.PutAsJsonAsync(url, value);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized && await TryRefresh())
            {
                response = await _httpClient.PutAsJsonAsync(url, value);
            }
            return response;
        }

        public async Task<HttpResponseMessage> DeleteAsync(string url)
        {
            await AttachToken();
            var response = await _httpClient.DeleteAsync(url);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized && await TryRefresh())
            {
                response = await _httpClient.DeleteAsync(url);
            }
            return response;
        }

        public async Task AttachToken()
        {
            if (_httpClient.DefaultRequestHeaders.Authorization == null)
            {
                var token = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", "authToken");
                if (!string.IsNullOrWhiteSpace(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }
            }
        }

        public async Task<bool> TryRefresh()
        {
            var token = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", "authToken");
            var refreshToken = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", "refreshToken");
            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(refreshToken))
            {
                return false;
            }

            var response = await _httpClient.PostAsJsonAsync("api/auth/refresh", new RefreshRequestDto
            {
                Token = token,
                RefreshToken = refreshToken
            });

            if (!response.IsSuccessStatusCode)
            {
                await ClearSession();
                return false;
            }

            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            if (result != null && result.IsAuthenticated)
            {
                await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "authToken", result.Token);
                await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "refreshToken", result.RefreshToken);
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.Token);
                ((JwtAuthenticationStateProvider)_authStateProvider).NotifyUserAuthentication(result.Token);
                return true;
            }

            await ClearSession();
            return false;
        }

        public async Task ClearSession()
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "authToken");
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "refreshToken");
            _httpClient.DefaultRequestHeaders.Authorization = null;
            ((JwtAuthenticationStateProvider)_authStateProvider).NotifyUserLogout();
        }

        public HttpClient Http => _httpClient;
    }
}
