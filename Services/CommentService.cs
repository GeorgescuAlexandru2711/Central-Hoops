using NBA_News.Models;
using NBA_News.Repository;

namespace NBA_News.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _repository;

        public CommentService(ICommentRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Comment> GetAllComments()
        {
            return _repository.GetAll();
        }

        public Comment? GetCommentById(int id)
        {
            return _repository.GetById(id);
        }

        public void CreateComment(Comment comment)
        {
            _repository.Create(comment);
        }

        public void UpdateComment(Comment comment)
        {
            _repository.Update(comment);
        }

        public void DeleteComment(int id)
        {
            _repository.Delete(id);
        }
    }
}
