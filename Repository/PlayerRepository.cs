using NBA_News.Models;
using Microsoft.EntityFrameworkCore;

namespace NBA_News.Repository
{
    public class PlayerRepository : IPlayerRepository
    {
        private readonly BloggingContext _context;

        public PlayerRepository(BloggingContext context)
        {
            _context = context;
        }

        public IEnumerable<Player> GetAll() => _context.Players.OrderBy(p => p.Rank).ToList();

        public Player? GetById(int id) => _context.Players.Find(id);

        public void Add(Player player) => _context.Players.Add(player);

        public void Update(Player player) => _context.Entry(player).State = EntityState.Modified;

        public void Delete(int id)
        {
            var player = _context.Players.Find(id);
            if (player != null) _context.Players.Remove(player);
        }

        public void Save() => _context.SaveChanges();
    }
}