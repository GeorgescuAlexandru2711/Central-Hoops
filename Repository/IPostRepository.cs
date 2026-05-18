using NBA_News.Models;
using System.Collections.Generic;

namespace NBA_News.Repository
{
    public interface IPostRepository
    {
        IEnumerable<Post> GetAllPosts();
        Post GetPostById(int id);
        void AddPost(Post post);
        void UpdatePost(Post post);
        void DeletePost(int id);
        void Save();
    }
}