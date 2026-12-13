using System.Net.Http.Json;
using MediaLib.Shared;

namespace MediaLib.Web.Services
{
    public class AdminApiService : IAdminApiService
    {
        private readonly ApiClient _api;

        public AdminApiService(ApiClient api)
        {
            _api = api;
        }

        public async Task<List<UserAdminDto>> GetUsers()
        {
            var response = await _api.GetAsync("api/admin/utilisateurs");
            if (!response.IsSuccessStatusCode) return new List<UserAdminDto>();
            return await response.Content.ReadFromJsonAsync<List<UserAdminDto>>() ?? new List<UserAdminDto>();
        }

        public async Task<HttpResponseMessage> UpdateRole(string id, string role)
        {
            return await _api.PutAsync($"api/admin/utilisateurs/{id}/role", new RoleUpdateDto { Role = role });
        }

        public async Task<HttpResponseMessage> SetActivation(string id, bool isActive)
        {
            return await _api.PutAsync($"api/admin/utilisateurs/{id}/activation", isActive);
        }
    }
}
