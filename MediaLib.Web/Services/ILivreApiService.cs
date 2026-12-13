using MediaLib.Shared;

namespace MediaLib.Web.Services
{
    public interface ILivreApiService
    {
        Task<PagedResult<LivreDto>> GetLivres(string? search, int? categorieId, string? sort, int page, int pageSize);
        Task<LivreDetailDto?> GetLivre(int id);
        Task<HttpResponseMessage> CreateLivre(LivreFormDto dto);
        Task<HttpResponseMessage> UpdateLivre(int id, LivreFormDto dto);
        Task<HttpResponseMessage> DeleteLivre(int id);
    }
}
