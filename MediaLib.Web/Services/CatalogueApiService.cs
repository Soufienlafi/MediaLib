using System.Net.Http.Json;
using MediaLib.Shared;

namespace MediaLib.Web.Services
{
    public class CatalogueApiService : ICatalogueApiService
    {
        private readonly ApiClient _api;

        public CatalogueApiService(ApiClient api)
        {
            _api = api;
        }

        public async Task<List<AuteurDto>> GetAuteurs()
        {
            var response = await _api.GetAsync("api/auteurs");
            if (!response.IsSuccessStatusCode) return new List<AuteurDto>();
            return await response.Content.ReadFromJsonAsync<List<AuteurDto>>() ?? new List<AuteurDto>();
        }

        public async Task<HttpResponseMessage> CreateAuteur(AuteurFormDto dto) => await _api.PostAsync("api/auteurs", dto);
        public async Task<HttpResponseMessage> UpdateAuteur(int id, AuteurFormDto dto) => await _api.PutAsync($"api/auteurs/{id}", dto);
        public async Task<HttpResponseMessage> DeleteAuteur(int id) => await _api.DeleteAsync($"api/auteurs/{id}");

        public async Task<List<CategorieDto>> GetCategories()
        {
            var response = await _api.GetAsync("api/categories");
            if (!response.IsSuccessStatusCode) return new List<CategorieDto>();
            return await response.Content.ReadFromJsonAsync<List<CategorieDto>>() ?? new List<CategorieDto>();
        }

        public async Task<HttpResponseMessage> CreateCategorie(CategorieFormDto dto) => await _api.PostAsync("api/categories", dto);
        public async Task<HttpResponseMessage> UpdateCategorie(int id, CategorieFormDto dto) => await _api.PutAsync($"api/categories/{id}", dto);
        public async Task<HttpResponseMessage> DeleteCategorie(int id) => await _api.DeleteAsync($"api/categories/{id}");
    }
}
