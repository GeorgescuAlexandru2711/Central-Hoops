using NBA_News.Models;

namespace NBA_News.Repository
{
    public interface IPlayerRepository
    {
        IEnumerable<Player> GetAll();
        Player? GetById(int id);
        void Add(Player player);
        void Update(Player player);
        void Delete(int id);
        void Save();
    }
}