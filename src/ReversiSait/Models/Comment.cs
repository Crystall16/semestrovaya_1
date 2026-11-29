using ReversiSait.Framework.Orm;

namespace ReversiSait.Models;

[Table("comments")]
public class Comment
{
    [Key, Column("id")] public int Id { get; set; }
    [Column("section_id")] public int SectionId { get; set; }
    [Column("user_id")] public int? UserId { get; set; }
    [Column("author_name")] public string AuthorName { get; set; } = "";
    [Column("text")] public string Text { get; set; } = "";
    [Column("rating")] public int Rating { get; set; }
    [Column("created_at")] public DateTime CreatedAt { get; set; } = DateTime.Now;
}
