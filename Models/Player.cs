using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models;

public class Player
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    [ForeignKey("Game")]
    public int GameId { get; set; }
    public Game? Game { get; set; }

    public string Number { get; set; } = string.Empty;
}