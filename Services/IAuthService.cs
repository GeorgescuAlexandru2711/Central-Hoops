using NBA_News.ViewModels;
using System.Threading.Tasks;

namespace NBA_News.Services
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(RegisterViewModel model);
        Task<bool> LoginAsync(LoginViewModel model);
        Task LogoutAsync();
    }
}
