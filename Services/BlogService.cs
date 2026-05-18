using NBA_News.Models;
using NBA_News.Repository;

namespace NBA_News.Services
{
    public class BlogService : IBlogService
    {
        private readonly IBlogRepository _repository;

        public BlogService(IBlogRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Blog> GetAllBlogs()
        {
            return _repository.GetAll();
        }

        public Blog? GetBlogById(int id)
        {
            return _repository.GetById(id);
        }

        public void CreateBlog(Blog blog)
        {
            _repository.Create(blog);
        }

        public void UpdateBlog(Blog blog)
        {
            _repository.Update(blog);
        }

        public void DeleteBlog(int id)
        {
            _repository.Delete(id);
        }
    }
}
