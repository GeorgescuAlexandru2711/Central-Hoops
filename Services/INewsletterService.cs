using System.Threading.Tasks;

namespace NBA_News.Services
{
    public interface INewsletterService
    {
        Task<bool> SubscribeAsync(string email);
    }
}
