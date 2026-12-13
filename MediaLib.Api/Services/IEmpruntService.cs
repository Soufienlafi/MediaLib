using MediaLib.Shared;

namespace MediaLib.Api.Services
{
    public interface IEmpruntService
    {
        Task<(bool Success, string Error, EmpruntDto? Emprunt)> EmprunterAsync(string userId, int livreId);
        Task<List<EmpruntDto>> GetMesEmpruntsAsync(string userId);
        Task<(bool Success, string Error, EmpruntDto? Emprunt)> RetournerAsync(int empruntId);
        Task<List<EmpruntDto>> GetEmpruntsAsync(bool? enRetard);
    }
}
