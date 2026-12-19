using System.Collections;
using System.Collections.Concurrent;
using System.Text.Json;

namespace Hotel.Common;

public class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : class, IEntity
{
    private readonly ConcurrentDictionary<Guid, T> _items = new();
    private readonly SemaphoreSlim _fileLock = new(1, 1);
    private readonly string _filePath;

    public CrudServiceAsync(string filePath = "hotel_data.json")
    {
        _filePath = filePath;
    }

    public Task<bool> CreateAsync(T element)
    {
        if (element == null)
        {
            return Task.FromResult(false);
        }

        bool added = _items.TryAdd(element.Id, element);
        return Task.FromResult(added);
    }

    public Task<T> ReadAsync(Guid id)
    {
        _items.TryGetValue(id, out T? item);
        return Task.FromResult(item!);
    }

    public Task<IEnumerable<T>> ReadAllAsync()
    {
        IEnumerable<T> snapshot = _items.Values.ToList();
        return Task.FromResult(snapshot);
    }

    public Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        if (page < 1 || amount <= 0)
        {
            return Task.FromResult(Enumerable.Empty<T>());
        }

        IEnumerable<T> result = _items.Values
            .Skip((page - 1) * amount)
            .Take(amount)
            .ToList();
        return Task.FromResult(result);
    }

    public Task<bool> UpdateAsync(T element)
    {
        if (element == null || !_items.ContainsKey(element.Id))
        {
            return Task.FromResult(false);
        }

        _items[element.Id] = element;
        return Task.FromResult(true);
    }

    public Task<bool> RemoveAsync(T element)
    {
        if (element == null)
        {
            return Task.FromResult(false);
        }

        bool removed = _items.TryRemove(element.Id, out _);
        return Task.FromResult(removed);
    }

    public async Task<bool> SaveAsync()
    {
        await _fileLock.WaitAsync();
        try
        {
            string? dir = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            await using var stream = new FileStream(
                _filePath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, useAsync: true);
            await JsonSerializer.SerializeAsync(stream, _items.Values.ToList(), options);
            return true;
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        return _items.Values.ToList().GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
