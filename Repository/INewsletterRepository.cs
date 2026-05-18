using NBA_News.Models;
using System.Threading.Tasks;

namespace NBA_News.Repository
{
    public interface INewsletterRepository
    {
        Task AddSubscriptionAsync(NewsletterSubscription subscription);
        Task<bool> EmailExistsAsync(string email);
    }
}
