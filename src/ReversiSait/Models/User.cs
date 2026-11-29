using ReversiSait.Framework.Orm;

namespace ReversiSait.Models;

[Table("users")]
public class User
{
    [Key, Column("id")] public int Id { get; set; }
    [Column("login")] public string Login { get; set; } = "";
    [Column("password_hash")] public string PasswordHash { get; set; } = "";
    [Column("role")] public string Role { get; set; } = "user";
    [Column("created_at")] public DateTime CreatedAt { get; set; } = DateTime.Now;
}
