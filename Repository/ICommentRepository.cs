using NBA_News.Models;

namespace NBA_News.Repository
{
    public interface ICommentRepository
    {
        IEnumerable<Comment> GetAll();
        Comment? GetById(int id);
        void Create(Comment comment);
        void Update(Comment comment);
        void Delete(int id);
    }
}
