using System.Text.Json;

namespace Hotel.Common;

public class CrudService<T> : ICrudService<T> where T : class, IEntity
{
    private List<T> _items = new();

    public void Create(T element)
    {
        _items.Add(element);
    }

    public T Read(Guid id)
    {
        return _items.FirstOrDefault(x => x.Id == id)!;
    }

    public IEnumerable<T> ReadAll()
    {
        return _items;
    }

    public void Update(T element)
    {
        int index = _items.FindIndex(x => x.Id == element.Id);
        if (index >= 0)
        {
            _items[index] = element;
        }
    }

    public void Remove(T element)
    {
        _items.RemoveAll(x => x.Id == element.Id);
    }

    public void Save(string FilePath)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(_items, options);
        File.WriteAllText(FilePath, json);
    }

    public void Load(string FilePath)
    {
        if (!File.Exists(FilePath))
        {
            _items = new List<T>();
            return;
        }

        string json = File.ReadAllText(FilePath);
        _items = JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
    }
}
