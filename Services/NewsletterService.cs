using NBA_News.Models;
using NBA_News.Repository;
using System.Threading.Tasks;

namespace NBA_News.Services
{
    public class NewsletterService : INewsletterService
    {
        private readonly INewsletterRepository _repository;

        public NewsletterService(INewsletterRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> SubscribeAsync(string email)
        {
            if (await _repository.EmailExistsAsync(email))
            {
                return false; // Already subscribed
            }

            var subscription = new NewsletterSubscription
            {
                Email = email
            };

            await _repository.AddSubscriptionAsync(subscription);
            return true;
        }
    }
}
