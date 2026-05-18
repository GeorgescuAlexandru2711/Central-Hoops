using NBA_News.Models;
using NBA_News.Repository;

namespace NBA_News.Services
{
    public class PlayerService : IPlayerService
    {
        private readonly IPlayerRepository _repository;

        public PlayerService(IPlayerRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Player> GetRankedPlayers() => _repository.GetAll();

        public Player? GetPlayer(int id) => _repository.GetById(id);

        public void CreatePlayer(Player player)
        {
            _repository.Add(player);
            _repository.Save();
        }

        public void UpdatePlayer(Player player)
        {
            _repository.Update(player);
            _repository.Save();
        }

        public void DeletePlayer(int id)
        {
            _repository.Delete(id);
            _repository.Save();
        }
    }
}