using MediaLib.Shared;

namespace MediaLib.Web.Services
{
    public interface ICatalogueApiService
    {
        Task<List<AuteurDto>> GetAuteurs();
        Task<HttpResponseMessage> CreateAuteur(AuteurFormDto dto);
        Task<HttpResponseMessage> UpdateAuteur(int id, AuteurFormDto dto);
        Task<HttpResponseMessage> DeleteAuteur(int id);
        Task<List<CategorieDto>> GetCategories();
        Task<HttpResponseMessage> CreateCategorie(CategorieFormDto dto);
        Task<HttpResponseMessage> UpdateCategorie(int id, CategorieFormDto dto);
        Task<HttpResponseMessage> DeleteCategorie(int id);
    }
}
