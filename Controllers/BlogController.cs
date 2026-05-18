using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NBA_News.Models;
using NBA_News.Services;

namespace NBA_News.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BlogController : Controller
    {
        private readonly IBlogService _blogService;

        public BlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        // GET: Blog
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View(_blogService.GetAllBlogs());
        }

        // GET: Blog/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Blog/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Url")] Blog blog)
        {
            if (ModelState.IsValid)
            {
                _blogService.CreateBlog(blog);
                return RedirectToAction(nameof(Index));
            }
            return View(blog);
        }

        // GET: Blog/Edit/5
        public IActionResult Edit(int id)
        {
            var blog = _blogService.GetBlogById(id);
            if (blog == null)
            {
                return NotFound();
            }
            return View(blog);
        }

        // POST: Blog/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("BlogId,Url")] Blog blog)
        {
            if (id != blog.BlogId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _blogService.UpdateBlog(blog);
                return RedirectToAction(nameof(Index));
            }
            return View(blog);
        }

        // POST: Blog/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _blogService.DeleteBlog(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
