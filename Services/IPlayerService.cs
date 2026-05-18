using NBA_News.Models;

namespace NBA_News.Services
{
    public interface IPlayerService
    {
        IEnumerable<Player> GetRankedPlayers();
        Player? GetPlayer(int id);
        void CreatePlayer(Player player);
        void UpdatePlayer(Player player);
        void DeletePlayer(int id);
    }
}