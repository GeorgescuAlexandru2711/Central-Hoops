using Microsoft.AspNetCore.Mvc;
using NBA_News.Services;
using System.Threading.Tasks;

namespace NBA_News.Controllers
{
    public class NewsletterController : Controller
    {
        private readonly INewsletterService _newsletterService;

        public NewsletterController(INewsletterService newsletterService)
        {
            _newsletterService = newsletterService;
        }

        [HttpPost]
        public async Task<IActionResult> Subscribe(string email, string returnUrl)
        {
            if (!string.IsNullOrEmpty(email))
            {
                var result = await _newsletterService.SubscribeAsync(email);
                if (result)
                {
                    TempData["NewsletterSuccess"] = "Thank you for subscribing to our newsletter!";
                }
                else
                {
                    TempData["NewsletterError"] = "This email is already subscribed.";
                }
            }
            else
            {
                TempData["NewsletterError"] = "Please enter a valid email address.";
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }
    }
}
