using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NBA_News.Models // <-- Modificat și aici
{
    public class Comment
    {
        [Key]
        public int CommentId { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime Date { get; set; }

        public int PostId { get; set; }

        [ForeignKey("PostId")]
        public virtual Post? Post { get; set; }
    }
}