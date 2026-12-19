using System.Collections;
using Hotel.Common;
using Hotel.Infrastructure.Models;

namespace Hotel.Infrastructure;

public class DbCrudServiceAsync<T> : ICrudServiceAsync<T> where T : class, IEntityModel
{
    private readonly IRepository<T> _repository;
    private readonly HotelContext _context;

    public DbCrudServiceAsync(IRepository<T> repository, HotelContext context)
    {
        _repository = repository;
        _context = context;
    }

    public async Task<bool> CreateAsync(T element)
    {
        if (element == null)
        {
            return false;
        }

        if (element.ExternalId == Guid.Empty)
        {
            element.ExternalId = Guid.NewGuid();
        }

        await _repository.AddAsync(element);
        return true;
    }

    public async Task<T> ReadAsync(Guid id)
    {
        var all = await _repository.GetAllAsync();
        return all.FirstOrDefault(x => x.ExternalId == id)!;
    }

    public async Task<IEnumerable<T>> ReadAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        if (page < 1 || amount <= 0)
        {
            return Enumerable.Empty<T>();
        }

        var all = await _repository.GetAllAsync();
        return all.Skip((page - 1) * amount).Take(amount).ToList();
    }

    public async Task<bool> UpdateAsync(T element)
    {
        if (element == null)
        {
            return false;
        }

        await _repository.Update(element);
        return true;
    }

    public async Task<bool> RemoveAsync(T element)
    {
        if (element == null)
        {
            return false;
        }

        await _repository.Delete(element);
        return true;
    }

    public async Task<bool> SaveAsync()
    {
        await _context.SaveChangesAsync();
        return true;
    }

    public IEnumerator<T> GetEnumerator()
    {
        return _repository.GetAllAsync().GetAwaiter().GetResult().GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
