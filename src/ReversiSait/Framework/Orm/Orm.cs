using System.Data;
using Npgsql;

namespace ReversiSait.Framework.Orm;

public class Orm<T> where T : new()
{
    private readonly string _connectionString;
    public static readonly EntityMap Map = new(typeof(T));

    public Orm(string connectionString)
    {
        _connectionString = connectionString;
    }

    public List<T> GetAll() => Query(SqlBuilder.SelectAll(Map));

    public T? GetById(int id) => Query(SqlBuilder.SelectById(Map), ("id", id)).FirstOrDefault();

    public List<T> Where(string column, object value) => Query(SqlBuilder.SelectWhere(Map, column), ("value", value));

    public int Insert(T entity)
    {
        using var connection = Open();
        using var command = new NpgsqlCommand(SqlBuilder.Insert(Map), connection);
        foreach (var (property, column) in Map.NonKeyColumns)
            command.Parameters.AddWithValue(column, property.GetValue(entity) ?? DBNull.Value);
        int id = Convert.ToInt32(command.ExecuteScalar());
        Map.KeyProperty.SetValue(entity, id);
        return id;
    }

    public void Update(T entity)
    {
        using var connection = Open();
        using var command = new NpgsqlCommand(SqlBuilder.Update(Map), connection);
        foreach (var (property, column) in Map.NonKeyColumns)
            command.Parameters.AddWithValue(column, property.GetValue(entity) ?? DBNull.Value);
        command.Parameters.AddWithValue("id", Map.KeyProperty.GetValue(entity)!);
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = Open();
        using var command = new NpgsqlCommand(SqlBuilder.Delete(Map), connection);
        command.Parameters.AddWithValue("id", id);
        command.ExecuteNonQuery();
    }

    private NpgsqlConnection Open()
    {
        var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        return connection;
    }

    private List<T> Query(string sql, params (string Name, object Value)[] parameters)
    {
        using var connection = Open();
        using var command = new NpgsqlCommand(sql, connection);
        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, value);
        using var reader = command.ExecuteReader();
        return ReadAll(reader);
    }

    public static List<T> ReadAll(IDataReader reader)
    {
        var list = new List<T>();
        while (reader.Read())
        {
            var entity = new T();
            foreach (var (property, column) in Map.Columns)
            {
                object value = reader[column];
                if (value is DBNull) continue;
                Type target = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                property.SetValue(entity, Convert.ChangeType(value, target));
            }
            list.Add(entity);
        }
        return list;
    }
}
