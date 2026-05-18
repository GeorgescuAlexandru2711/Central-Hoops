using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace NBA_News.Models
{
    public class BloggingContext : IdentityDbContext<IdentityUser>
    {
        public BloggingContext(DbContextOptions<BloggingContext> options)
            : base(options)
        {
        }

        public DbSet<Blog> Blogs { get; set; } = default!;
        public DbSet<Post> Posts { get; set; } = default!;
        public DbSet<Comment> Comments { get; set; } = default!;
        public DbSet<Player> Players { get; set; } = default!;
        public DbSet<NewsletterSubscription> NewsletterSubscriptions { get; set; } = default!;
    }
}