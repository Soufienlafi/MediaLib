using MediaLib.Shared;

namespace MediaLib.Api.Services
{
    public interface ILivreService
    {
        Task<PagedResult<LivreDto>> GetLivresAsync(string? search, int? categorieId, string? sort, int page, int pageSize);
        Task<LivreDetailDto?> GetLivreAsync(int id);
        Task<(bool Success, string Error, LivreDto? Livre)> CreateLivreAsync(LivreFormDto dto);
        Task<(bool Success, string Error, LivreDto? Livre)> UpdateLivreAsync(int id, LivreFormDto dto);
        Task<(bool Success, string Error)> DeleteLivreAsync(int id);
    }
}
