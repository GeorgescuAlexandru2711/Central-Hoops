using NBA_News.Models;
using Microsoft.EntityFrameworkCore;

namespace NBA_News.Repository
{
    public class CommentRepository : ICommentRepository
    {
        private readonly BloggingContext _context;

        public CommentRepository(BloggingContext context)
        {
            _context = context;
        }

        public IEnumerable<Comment> GetAll()
        {
            return _context.Comments.Include(c => c.Post).Include(c => c.User).ToList();
        }

        public Comment? GetById(int id)
        {
            return _context.Comments.Include(c => c.Post).Include(c => c.User).FirstOrDefault(c => c.CommentId == id);
        }

        public void Create(Comment comment)
        {
            _context.Comments.Add(comment);
            _context.SaveChanges();
        }

        public void Update(Comment comment)
        {
            _context.Comments.Update(comment);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var comment = _context.Comments.Find(id);
            if (comment != null)
            {
                _context.Comments.Remove(comment);
                _context.SaveChanges();
            }
        }
    }
}
