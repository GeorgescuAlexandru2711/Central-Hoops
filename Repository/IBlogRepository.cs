using NBA_News.Models;

namespace NBA_News.Repository
{
    public interface IBlogRepository
    {
        IEnumerable<Blog> GetAll();
        Blog? GetById(int id);
        void Create(Blog blog);
        void Update(Blog blog);
        void Delete(int id);
    }
}
