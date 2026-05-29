namespace Models;

public class Game
{
    public int Id { get; set; }
    public string TeamA { get; set; } = string.Empty;
    public string TeamB { get; set; } = string.Empty;
    public int ScoreA { get; set; }
    public int ScoreB { get; set; }
}