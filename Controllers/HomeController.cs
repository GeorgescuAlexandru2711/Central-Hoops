using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NBA_News.Models;

namespace NBA_News.Controllers;

public class HomeController : Controller
{
    private static List<NewsArticle> _articles = new List<NewsArticle>
    {
        new NewsArticle { Id = 1, Title = "LeBron Shines in Overtime Thriller!", Team = "Lakers", Summary = "The Los Angeles Lakers secured a massive victory last night.", ImageUrl = "/images/lebron.jpg" },
        new NewsArticle { Id = 2, Title = "Curry Hits 10 Threes in Blowout Win", Team = "Warriors", Summary = "Golden State Warriors dominate once again from beyond the arc.", ImageUrl = "/images/curry.jpg" },
        new NewsArticle { Id = 3, Title = "Jokic Records Another Triple-Double", Team = "Nuggets", Summary = "Nikola Jokic puts up 30 points, 15 rebounds, and 12 assists in a dominant win over the Timberwolves.", ImageUrl = "/images/jokic.jpg" },
        new NewsArticle { Id = 4, Title = "Celtics Extend Winning Streak to 10", Team = "Celtics", Summary = "Boston continues to look like the team to beat in the East after blowing out their rivals.", ImageUrl = "/images/celtics.jpg" },
        new NewsArticle { Id = 5, Title = "Luka Magic: 50-Point Game Stuns Clippers", Team = "Mavericks", Summary = "Luka Doncic hits a step-back buzzer-beater to cap off a historic 50-point performance.", ImageUrl = "/images/lukadonic.jpg" },
        new NewsArticle { Id = 6, Title = "Ant-Man Soars: Spectacular Dunk of the Year", Team = "Timberwolves", Summary = "Anthony Edwards delivers a poster dunk that has the entire basketball world talking.", ImageUrl = "/images/antman.jpg" },
        new NewsArticle { Id = 7, Title = "Wemby Blocks 8 Shots in Rookie Masterclass", Team = "Spurs", Summary = "Victor Wembanyama shows why he is a generational talent with an incredible defensive showing.", ImageUrl = "/images/wemby.jpg" },
        new NewsArticle { Id = 8, Title = "Brunson Leads Knicks to Thrilling OT Victory", Team = "Knicks", Summary = "Jalen Brunson scores 40 points as New York defends Madison Square Garden in a classic matchup.", ImageUrl = "/images/brunson.jpg" }
    };

    public IActionResult Index(string searchString)
    {
        var articles = _articles.AsEnumerable();

        if (!string.IsNullOrEmpty(searchString))
        {
            articles = articles.Where(a => a.Title.Contains(searchString, StringComparison.OrdinalIgnoreCase) || 
                                           a.Team.Contains(searchString, StringComparison.OrdinalIgnoreCase));
        }

        ViewData["CurrentFilter"] = searchString;
        return View(articles.ToList());
    }

    public IActionResult Details(int id)
    {
        var article = _articles.FirstOrDefault(a => a.Id == id);
        if (article == null) return NotFound(); 
        return View(article);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(NewsArticle newArticle)
    {
        newArticle.Id = _articles.Any() ? _articles.Max(a => a.Id) + 1 : 1;
        
        if (string.IsNullOrEmpty(newArticle.ImageUrl))
        {
            newArticle.ImageUrl = "https://cdn.nba.com/logos/nba/nba-logoman-word-white.svg";
        }

        _articles.Add(newArticle);
        return RedirectToAction("Index");
    }

    public IActionResult Standings()
    {
        var standings = new List<TeamStanding>
        {
            new TeamStanding { Rank = 1, TeamName = "Boston Celtics", Wins = 60, Losses = 16, Conference = "East" },
            new TeamStanding { Rank = 2, TeamName = "Milwaukee Bucks", Wins = 55, Losses = 21, Conference = "East" },
            new TeamStanding { Rank = 3, TeamName = "New York Knicks", Wins = 52, Losses = 24, Conference = "East" },
            new TeamStanding { Rank = 4, TeamName = "Cleveland Cavaliers", Wins = 50, Losses = 26, Conference = "East" },
            new TeamStanding { Rank = 5, TeamName = "Orlando Magic", Wins = 48, Losses = 28, Conference = "East" },
            new TeamStanding { Rank = 6, TeamName = "Indiana Pacers", Wins = 47, Losses = 29, Conference = "East" },
            new TeamStanding { Rank = 7, TeamName = "Philadelphia 76ers", Wins = 45, Losses = 31, Conference = "East" },
            new TeamStanding { Rank = 8, TeamName = "Miami Heat", Wins = 44, Losses = 32, Conference = "East" },
            new TeamStanding { Rank = 9, TeamName = "Chicago Bulls", Wins = 40, Losses = 36, Conference = "East" },
            new TeamStanding { Rank = 10, TeamName = "Atlanta Hawks", Wins = 38, Losses = 38, Conference = "East" },
            new TeamStanding { Rank = 11, TeamName = "Brooklyn Nets", Wins = 35, Losses = 41, Conference = "East" },
            new TeamStanding { Rank = 12, TeamName = "Toronto Raptors", Wins = 30, Losses = 46, Conference = "East" },
            new TeamStanding { Rank = 13, TeamName = "Charlotte Hornets", Wins = 25, Losses = 51, Conference = "East" },
            new TeamStanding { Rank = 14, TeamName = "Washington Wizards", Wins = 15, Losses = 61, Conference = "East" },
            new TeamStanding { Rank = 15, TeamName = "Detroit Pistons", Wins = 12, Losses = 64, Conference = "East" },

            new TeamStanding { Rank = 1, TeamName = "Oklahoma City Thunder", Wins = 58, Losses = 18, Conference = "West" },
            new TeamStanding { Rank = 2, TeamName = "Denver Nuggets", Wins = 56, Losses = 20, Conference = "West" },
            new TeamStanding { Rank = 3, TeamName = "Minnesota Timberwolves", Wins = 55, Losses = 21, Conference = "West" },
            new TeamStanding { Rank = 4, TeamName = "LA Clippers", Wins = 52, Losses = 24, Conference = "West" },
            new TeamStanding { Rank = 5, TeamName = "Dallas Mavericks", Wins = 50, Losses = 26, Conference = "West" },
            new TeamStanding { Rank = 6, TeamName = "Phoenix Suns", Wins = 48, Losses = 28, Conference = "West" },
            new TeamStanding { Rank = 7, TeamName = "New Orleans Pelicans", Wins = 47, Losses = 29, Conference = "West" },
            new TeamStanding { Rank = 8, TeamName = "Los Angeles Lakers", Wins = 45, Losses = 31, Conference = "West" },
            new TeamStanding { Rank = 9, TeamName = "Sacramento Kings", Wins = 44, Losses = 32, Conference = "West" },
            new TeamStanding { Rank = 10, TeamName = "Golden State Warriors", Wins = 42, Losses = 34, Conference = "West" },
            new TeamStanding { Rank = 11, TeamName = "Houston Rockets", Wins = 39, Losses = 37, Conference = "West" },
            new TeamStanding { Rank = 12, TeamName = "Utah Jazz", Wins = 32, Losses = 44, Conference = "West" },
            new TeamStanding { Rank = 13, TeamName = "Memphis Grizzlies", Wins = 28, Losses = 48, Conference = "West" },
            new TeamStanding { Rank = 14, TeamName = "Portland Trail Blazers", Wins = 22, Losses = 54, Conference = "West" },
            new TeamStanding { Rank = 15, TeamName = "San Antonio Spurs", Wins = 18, Losses = 58, Conference = "West" }
        };

        return View(standings);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}