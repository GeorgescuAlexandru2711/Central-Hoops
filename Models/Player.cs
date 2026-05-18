using System.ComponentModel.DataAnnotations;

namespace NBA_News.Models
{
    public class Player
    {
        [Key]
        public int PlayerId { get; set; }

        [Required(ErrorMessage = "Numele este obligatoriu")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Echipa este obligatorie")]
        public string Team { get; set; } = string.Empty;

        [Range(1, 1000, ErrorMessage = "Rank-ul trebuie să fie între 1 și 1000")]
        public int Rank { get; set; }

        public double PointsPerGame { get; set; }
    }
}