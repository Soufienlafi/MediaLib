using MediaLib.Shared;

namespace MediaLib.Web.Services
{
    public interface IAdminApiService
    {
        Task<List<UserAdminDto>> GetUsers();
        Task<HttpResponseMessage> UpdateRole(string id, string role);
        Task<HttpResponseMessage> SetActivation(string id, bool isActive);
    }
}
