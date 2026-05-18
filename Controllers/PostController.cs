using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NBA_News.Models;
using NBA_News.Services;

namespace NBA_News.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PostController : Controller
    {
        private readonly IPostService _postService;

        // Injectăm serviciul, NU contextul bazei de date (conform cerinței)
        public PostController(IPostService postService)
        {
            _postService = postService;
        }

        // 1. AFISARE SI CAUTARE (Functionalitate non-CRUD cerută: Search)
        [AllowAnonymous]
        public IActionResult Index(string searchString)
        {
            var posts = _postService.SearchByTitle(searchString);
            ViewData["CurrentFilter"] = searchString;
            return View(posts);
        }

        // 2. PAGINA DE CREARE (GET)
        public IActionResult Create()
        {
            return View();
        }

        // 3. SALVARE POSTARE NOUA (POST - CRUD: Create)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Title,Content")] Post post)
        {
            if (ModelState.IsValid)
            {
                _postService.Create(post);
                return RedirectToAction(nameof(Index));
            }
            return View(post);
        }

        // 4. PAGINA DE EDITARE (GET)
        public IActionResult Edit(int id)
        {
            var post = _postService.GetById(id);
            if (post == null) return NotFound();
            return View(post);
        }

        // 5. SALVARE MODIFICARI (POST - CRUD: Update)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("PostId,Title,Content,Date")] Post post)
        {
            if (id != post.PostId) return NotFound();

            if (ModelState.IsValid)
            {
                _postService.Update(post);
                return RedirectToAction(nameof(Index));
            }
            return View(post);
        }

        // 6. STERGERE (POST - CRUD: Delete)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _postService.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}