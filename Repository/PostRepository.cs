using NBA_News.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace NBA_News.Repository
{
    public class PostRepository : IPostRepository
    {
        // Am schimbat aici în BloggingContext
        private readonly BloggingContext _context;

        public PostRepository(BloggingContext context)
        {
            _context = context;
        }

        public IEnumerable<Post> GetAllPosts() => _context.Posts.ToList();

        public Post GetPostById(int id) => _context.Posts.Find(id);

        public void AddPost(Post post) => _context.Posts.Add(post);

        public void UpdatePost(Post post) => _context.Posts.Update(post);

        public void DeletePost(int id)
        {
            var post = _context.Posts.Find(id);
            if (post != null) _context.Posts.Remove(post);
        }

        public void Save() => _context.SaveChanges();
    }
}