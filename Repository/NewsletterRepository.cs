using Microsoft.EntityFrameworkCore;
using NBA_News.Models;
using System.Threading.Tasks;

namespace NBA_News.Repository
{
    public class NewsletterRepository : INewsletterRepository
    {
        private readonly BloggingContext _context;

        public NewsletterRepository(BloggingContext context)
        {
            _context = context;
        }

        public async Task AddSubscriptionAsync(NewsletterSubscription subscription)
        {
            await _context.NewsletterSubscriptions.AddAsync(subscription);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.NewsletterSubscriptions.AnyAsync(s => s.Email == email);
        }
    }
}
