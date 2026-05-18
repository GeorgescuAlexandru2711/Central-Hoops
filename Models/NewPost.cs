namespace NBA_News.Models;

public class NewsPost
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Team { get; set; } = string.Empty; 
    public string ImageUrl { get; set; } = string.Empty;
    public DateTime PublishedDate { get; set; } = DateTime.Now;
}