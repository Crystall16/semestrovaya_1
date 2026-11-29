using System.Reflection;

namespace ReversiSait.Framework.Orm;

public class EntityMap
{
    public string Table { get; }
    public string KeyColumn { get; } = null!;
    public PropertyInfo KeyProperty { get; } = null!;
    public List<(PropertyInfo Property, string Column)> Columns { get; } = new();

    public EntityMap(Type type)
    {
        Table = type.GetCustomAttribute<TableAttribute>()?.Name
                ?? throw new InvalidOperationException($"У класса {type.Name} нет атрибута [Table]");

        foreach (PropertyInfo prop in type.GetProperties())
        {
            var column = prop.GetCustomAttribute<ColumnAttribute>();
            if (column == null) continue;
            Columns.Add((prop, column.Name));
            if (prop.GetCustomAttribute<KeyAttribute>() != null)
            {
                KeyProperty = prop;
                KeyColumn = column.Name;
            }
        }

        if (KeyProperty == null || KeyColumn == null)
            throw new InvalidOperationException($"У класса {type.Name} нет свойства с [Key]");
    }

    public IEnumerable<(PropertyInfo Property, string Column)> NonKeyColumns =>
        Columns.Where(c => c.Column != KeyColumn);
}
