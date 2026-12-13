using MediaLib.Shared;

namespace MediaLib.Web.Services
{
    public interface IEmpruntApiService
    {
        Task<List<EmpruntDto>> GetMesEmprunts();
        Task<HttpResponseMessage> Emprunter(int livreId);
        Task<List<EmpruntDto>> GetEmprunts(bool? enRetard);
        Task<HttpResponseMessage> Retourner(int id);
    }
}
