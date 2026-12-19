using Hotel.Infrastructure;
using LiteDB;

namespace Hotel.Nosql;

public class LiteDbRepository<T> : IRepository<T>, IDisposable where T : class
{
    private readonly LiteDatabase _database;
    private readonly ILiteCollection<T> _collection;

    public LiteDbRepository(string dbPath = "hotel_nosql.db")
    {
        _database = new LiteDatabase(dbPath);
        _collection = _database.GetCollection<T>(typeof(T).Name);
    }

    public Task<T> GetByIdAsync(int id)
    {
        return Task.FromResult(_collection.FindById(id)!);
    }

    public Task<IEnumerable<T>> GetAllAsync()
    {
        IEnumerable<T> items = _collection.FindAll().ToList();
        return Task.FromResult(items);
    }

    public Task AddAsync(T entity)
    {
        _collection.Insert(entity);
        return Task.CompletedTask;
    }

    public Task Update(T entity)
    {
        _collection.Update(entity);
        return Task.CompletedTask;
    }

    public Task Delete(T entity)
    {
        var idProp = typeof(T).GetProperty("Id");
        if (idProp != null && idProp.GetValue(entity) is int id)
        {
            _collection.Delete(id);
        }
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _database.Dispose();
    }
}
