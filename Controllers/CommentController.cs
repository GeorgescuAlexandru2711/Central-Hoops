using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NBA_News.Models;
using NBA_News.Services;

namespace NBA_News.Controllers
{
    [Authorize]
    public class CommentController : Controller
    {
        private readonly ICommentService _commentService;
        private readonly IPostService _postService;

        public CommentController(ICommentService commentService, IPostService postService)
        {
            _commentService = commentService;
            _postService = postService;
        }

        // GET: Comment
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View(_commentService.GetAllComments());
        }

        // GET: Comment/Create
        public IActionResult Create()
        {
            ViewData["PostId"] = new SelectList(_postService.GetAll(), "PostId", "Title");
            return View();
        }

        // POST: Comment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Content,Date,PostId")] Comment comment)
        {
            if (ModelState.IsValid)
            {
                _commentService.CreateComment(comment);
                return RedirectToAction(nameof(Index));
            }
            ViewData["PostId"] = new SelectList(_postService.GetAll(), "PostId", "Title", comment.PostId);
            return View(comment);
        }

        // GET: Comment/Edit/5
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var comment = _commentService.GetCommentById(id);
            if (comment == null)
            {
                return NotFound();
            }
            ViewData["PostId"] = new SelectList(_postService.GetAll(), "PostId", "Title", comment.PostId);
            return View(comment);
        }

        // POST: Comment/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id, [Bind("CommentId,Content,Date,PostId")] Comment comment)
        {
            if (id != comment.CommentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _commentService.UpdateComment(comment);
                return RedirectToAction(nameof(Index));
            }
            ViewData["PostId"] = new SelectList(_postService.GetAll(), "PostId", "Title", comment.PostId);
            return View(comment);
        }

        // POST: Comment/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteConfirmed(int id)
        {
            _commentService.DeleteComment(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
