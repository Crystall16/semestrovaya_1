using ReversiSait.Framework.Orm;

namespace ReversiSait.Models;

[Table("doc_sections")]
public class DocSection
{
    [Key, Column("id")] public int Id { get; set; }
    [Column("title")] public string Title { get; set; } = "";
    [Column("content")] public string Content { get; set; } = "";
    [Column("sort_order")] public int SortOrder { get; set; }
    [Column("updated_at")] public DateTime UpdatedAt { get; set; } = DateTime.Now;
    [Column("author_id")] public int? AuthorId { get; set; }
}
