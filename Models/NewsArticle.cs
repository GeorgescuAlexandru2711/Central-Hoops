namespace NBA_News.Models;

public class NewsArticle
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Team { get; set; } = "";
    public string Summary { get; set; } = "";
    public string ImageUrl { get; set; } = "";
}