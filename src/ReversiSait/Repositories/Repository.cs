using ReversiSait.Framework;
using ReversiSait.Framework.Orm;

namespace ReversiSait.Repositories;

public class Repository<T> where T : new()
{
    protected readonly Orm<T> Orm = new(AppSettings.Current.ConnectionString);

    public List<T> GetAll() => Orm.GetAll();
    public T? GetById(int id) => Orm.GetById(id);
    public int Add(T entity) => Orm.Insert(entity);
    public void Update(T entity) => Orm.Update(entity);
    public void Delete(int id) => Orm.Delete(id);
}
