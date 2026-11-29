using ReversiSait.Framework.Orm;

namespace ReversiSait.Models;

[Table("matches")]
public class Match
{
    [Key, Column("id")] public int Id { get; set; }
    [Column("code")] public string Code { get; set; } = "";
    [Column("player1_name")] public string Player1Name { get; set; } = "";
    [Column("player2_name")] public string Player2Name { get; set; } = "";
    [Column("player3_name")] public string? Player3Name { get; set; }
    [Column("player4_name")] public string? Player4Name { get; set; }
    [Column("game")] public string Game { get; set; } = "Reversi";
    [Column("state_json")] public string StateJson { get; set; } = "";
    [Column("status")] public string Status { get; set; } = "active";
    [Column("winner")] public string? Winner { get; set; }
    [Column("created_at")] public DateTime CreatedAt { get; set; } = DateTime.Now;
    [Column("user_id")] public int? UserId { get; set; }
}
