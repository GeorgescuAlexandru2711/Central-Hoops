using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NBA_News.Models // <-- Aici era problema veche!
{
    public class Post
    {
        [Key]
        public int PostId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime Date { get; set; }

        public virtual ICollection<Comment>? Comments { get; set; }
    }
}