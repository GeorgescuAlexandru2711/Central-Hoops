using System;
using System.ComponentModel.DataAnnotations;

namespace NBA_News.Models
{
    public class NewsletterSubscription
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public DateTime SubscribedDate { get; set; } = DateTime.UtcNow;
    }
}
