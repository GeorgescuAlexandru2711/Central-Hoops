using NBA_News.Models;

namespace NBA_News.Services
{
    public interface ICommentService
    {
        IEnumerable<Comment> GetAllComments();
        Comment? GetCommentById(int id);
        void CreateComment(Comment comment);
        void UpdateComment(Comment comment);
        void DeleteComment(int id);
    }
}
