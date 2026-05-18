using NBA_News.Models;

namespace NBA_News.Services
{
    public interface IBlogService
    {
        IEnumerable<Blog> GetAllBlogs();
        Blog? GetBlogById(int id);
        void CreateBlog(Blog blog);
        void UpdateBlog(Blog blog);
        void DeleteBlog(int id);
    }
}
