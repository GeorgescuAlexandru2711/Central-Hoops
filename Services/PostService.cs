using NBA_News.Models;
using NBA_News.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NBA_News.Services
{
    public class PostService : IPostService
    {
        private readonly IPostRepository _postRepository;

        public PostService(IPostRepository postRepository)
        {
            _postRepository = postRepository;
        }

        public IEnumerable<Post> GetAll() => _postRepository.GetAllPosts();

        public Post GetById(int id) => _postRepository.GetPostById(id);

        public void Create(Post post)
        {
            post.Date = DateTime.Now;
            _postRepository.AddPost(post);
            _postRepository.Save();
        }

        public void Update(Post post)
        {
            _postRepository.UpdatePost(post);
            _postRepository.Save();
        }

        public void Delete(int id)
        {
            _postRepository.DeletePost(id);
            _postRepository.Save();
        }

        public IEnumerable<Post> SearchByTitle(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return GetAll();
            return _postRepository.GetAllPosts()
                .Where(p => p.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }
    }
}