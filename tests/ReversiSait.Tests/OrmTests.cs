using System.Data;
using ReversiSait.Framework.Orm;
using ReversiSait.Models;

namespace ReversiSait.Tests;

public class OrmTests
{
    private readonly EntityMap _map = new(typeof(User));

    [Fact]
    public void MapReadsAttributes()
    {
        Assert.Equal("users", _map.Table);
        Assert.Equal("id", _map.KeyColumn);
        Assert.Equal(5, _map.Columns.Count);
    }

    [Fact]
    public void GeneratesParameterizedSql()
    {
        Assert.Equal("SELECT id, login, password_hash, role, created_at FROM users WHERE id = @id", SqlBuilder.SelectById(_map));
        Assert.Equal("INSERT INTO users (login, password_hash, role, created_at) VALUES (@login, @password_hash, @role, @created_at) RETURNING id",
            SqlBuilder.Insert(_map));
        Assert.Equal("UPDATE users SET login = @login, password_hash = @password_hash, role = @role, created_at = @created_at WHERE id = @id",
            SqlBuilder.Update(_map));
        Assert.Equal("DELETE FROM users WHERE id = @id", SqlBuilder.Delete(_map));
        Assert.EndsWith("WHERE login = @value ORDER BY id", SqlBuilder.SelectWhere(_map, "login"));
    }

    [Fact]
    public void WhereRejectsUnknownColumn_SqlInjection()
    {
        Assert.Throws<ArgumentException>(() => SqlBuilder.SelectWhere(_map, "login; DROP TABLE users"));
    }

    [Fact]
    public void MapsRowsToObjects_WithNulls()
    {
        var table = new DataTable();
        foreach (var column in new[] { "id", "section_id", "user_id", "author_name", "text", "rating", "created_at" })
            table.Columns.Add(column);
        table.Rows.Add(7, 3, DBNull.Value, "Гость", "Текст", 5, new DateTime(2026, 11, 13));

        Comment comment = Orm<Comment>.ReadAll(table.CreateDataReader()).Single();

        Assert.Equal(7, comment.Id);
        Assert.Equal(3, comment.SectionId);
        Assert.Null(comment.UserId);
        Assert.Equal("Гость", comment.AuthorName);
        Assert.Equal(5, comment.Rating);
    }

    [Fact]
    public void MatchIsSearchedByCodeParameter()
    {
        var map = new EntityMap(typeof(Match));
        Assert.Contains(map.Columns, c => c.Column == "code");
        Assert.EndsWith("WHERE code = @value ORDER BY id", SqlBuilder.SelectWhere(map, "code"));
    }
}
