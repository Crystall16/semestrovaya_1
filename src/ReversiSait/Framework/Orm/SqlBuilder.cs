namespace ReversiSait.Framework.Orm;

public static class SqlBuilder
{
    private static string ColumnList(EntityMap map) => string.Join(", ", map.Columns.Select(c => c.Column));

    public static string SelectAll(EntityMap map) =>
        $"SELECT {ColumnList(map)} FROM {map.Table} ORDER BY {map.KeyColumn}";

    public static string SelectById(EntityMap map) =>
        $"SELECT {ColumnList(map)} FROM {map.Table} WHERE {map.KeyColumn} = @id";

    public static string SelectWhere(EntityMap map, string column)
    {
        if (map.Columns.All(c => c.Column != column))
            throw new ArgumentException($"Столбца {column} нет в таблице {map.Table}");
        return $"SELECT {ColumnList(map)} FROM {map.Table} WHERE {column} = @value ORDER BY {map.KeyColumn}";
    }

    public static string Insert(EntityMap map)
    {
        var columns = map.NonKeyColumns.Select(c => c.Column).ToList();
        string names = string.Join(", ", columns);
        string parameters = string.Join(", ", columns.Select(c => "@" + c));
        return $"INSERT INTO {map.Table} ({names}) VALUES ({parameters}) RETURNING {map.KeyColumn}";
    }

    public static string Update(EntityMap map)
    {
        string sets = string.Join(", ", map.NonKeyColumns.Select(c => $"{c.Column} = @{c.Column}"));
        return $"UPDATE {map.Table} SET {sets} WHERE {map.KeyColumn} = @id";
    }

    public static string Delete(EntityMap map) =>
        $"DELETE FROM {map.Table} WHERE {map.KeyColumn} = @id";
}
