using System.Net.Http.Json;
using MediaLib.Shared;

namespace MediaLib.Web.Services
{
    public class LivreApiService : ILivreApiService
    {
        private readonly ApiClient _api;

        public LivreApiService(ApiClient api)
        {
            _api = api;
        }

        public async Task<PagedResult<LivreDto>> GetLivres(string? search, int? categorieId, string? sort, int page, int pageSize)
        {
            var url = $"api/livres?page={page}&pageSize={pageSize}";
            if (!string.IsNullOrWhiteSpace(search)) url += $"&search={Uri.EscapeDataString(search)}";
            if (categorieId.HasValue) url += $"&categorieId={categorieId.Value}";
            if (!string.IsNullOrWhiteSpace(sort)) url += $"&sort={Uri.EscapeDataString(sort)}";

            var response = await _api.GetAsync(url);
            if (!response.IsSuccessStatusCode) return new PagedResult<LivreDto>();
            return await response.Content.ReadFromJsonAsync<PagedResult<LivreDto>>() ?? new PagedResult<LivreDto>();
        }

        public async Task<LivreDetailDto?> GetLivre(int id)
        {
            var response = await _api.GetAsync($"api/livres/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<LivreDetailDto>();
        }

        public async Task<HttpResponseMessage> CreateLivre(LivreFormDto dto)
        {
            return await _api.PostAsync("api/livres", dto);
        }

        public async Task<HttpResponseMessage> UpdateLivre(int id, LivreFormDto dto)
        {
            return await _api.PutAsync($"api/livres/{id}", dto);
        }

        public async Task<HttpResponseMessage> DeleteLivre(int id)
        {
            return await _api.DeleteAsync($"api/livres/{id}");
        }
    }
}
