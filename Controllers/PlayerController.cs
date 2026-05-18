using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NBA_News.Models;
using NBA_News.Services;

namespace NBA_News.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PlayerController : Controller
    {
        private readonly IPlayerService _playerService;

        public PlayerController(IPlayerService playerService)
        {
            _playerService = playerService;
        }

        // Listare Jucători
        [AllowAnonymous]
        public IActionResult Index()
        {
            var players = _playerService.GetRankedPlayers();
            return View(players);
        }

        // Pagina de adăugare
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Player player)
        {
            if (ModelState.IsValid)
            {
                _playerService.CreatePlayer(player);
                return RedirectToAction(nameof(Index));
            }
            return View(player);
        }

        // Pagina de editare
        public IActionResult Edit(int id)
        {
            var player = _playerService.GetPlayer(id);
            if (player == null) return NotFound();
            return View(player);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Player player)
        {
            if (id != player.PlayerId) return NotFound();
            if (ModelState.IsValid)
            {
                _playerService.UpdatePlayer(player);
                return RedirectToAction(nameof(Index));
            }
            return View(player);
        }

        // Ștergere
        [HttpPost]
        public IActionResult Delete(int id)
        {
            _playerService.DeletePlayer(id);
            return RedirectToAction(nameof(Index));
        }
    }
}