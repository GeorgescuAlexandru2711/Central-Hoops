namespace NBA_News.Models;

public class TeamStanding
{
    public int Rank { get; set; }
    public string TeamName { get; set; } = "";
    public int Wins { get; set; }
    public int Losses { get; set; }
    public string Conference { get; set; } = "";
}