using System.Net.Http.Json;
using MediaLib.Shared;

namespace MediaLib.Web.Services
{
    public class EmpruntApiService : IEmpruntApiService
    {
        private readonly ApiClient _api;

        public EmpruntApiService(ApiClient api)
        {
            _api = api;
        }

        public async Task<List<EmpruntDto>> GetMesEmprunts()
        {
            var response = await _api.GetAsync("api/emprunts/moi");
            if (!response.IsSuccessStatusCode) return new List<EmpruntDto>();
            return await response.Content.ReadFromJsonAsync<List<EmpruntDto>>() ?? new List<EmpruntDto>();
        }

        public async Task<HttpResponseMessage> Emprunter(int livreId)
        {
            return await _api.PostAsync("api/emprunts", new EmpruntCreateDto { LivreId = livreId });
        }

        public async Task<List<EmpruntDto>> GetEmprunts(bool? enRetard)
        {
            var url = "api/emprunts";
            if (enRetard.HasValue) url += $"?enRetard={enRetard.Value.ToString().ToLower()}";
            var response = await _api.GetAsync(url);
            if (!response.IsSuccessStatusCode) return new List<EmpruntDto>();
            return await response.Content.ReadFromJsonAsync<List<EmpruntDto>>() ?? new List<EmpruntDto>();
        }

        public async Task<HttpResponseMessage> Retourner(int id)
        {
            return await _api.PostAsync<object?>($"api/emprunts/{id}/retour", null);
        }
    }
}
