using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models;

public class Point
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    [ForeignKey("Game")]
    public int GameId { get; set; }
    public Game? Game { get; set; }
    [ForeignKey("Player")]
    public int PlayerId { get; set; }
    public Player? Player { get; set; }
    public int Points { get; set; }

    public int Quarter { get; set; }
}