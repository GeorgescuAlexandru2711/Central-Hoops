using NBA_News.Models;
using System.Collections.Generic;

namespace NBA_News.Services
{
    public interface IPostService
    {
        IEnumerable<Post> GetAll();
        Post GetById(int id);
        void Create(Post post);
        void Update(Post post);
        void Delete(int id);
        IEnumerable<Post> SearchByTitle(string keyword);
    }
}