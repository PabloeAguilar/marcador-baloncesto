using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models;

public class Game
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public string TeamA { get; set; } = string.Empty;
    public string TeamB { get; set; } = string.Empty;
    public int ScoreA { get; set; }
    public int ScoreB { get; set; }

    public List<Player> PlayersTeamA { get; set; } = [];
    public List<Player> PlayersTeamB { get; set; } = [];
    public List<Foul> FoulsTeamA { get; set; } = [];
    public List<Foul> FoulsTeamB { get; set; } = [];
    public List<TeamPoint> PointsTeamA { get; set; } = [];
    public List<TeamPoint> PointsTeamB { get; set; } = [];

}