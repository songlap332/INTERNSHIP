namespace Week3.Search;

public interface IEntity { int Id { get; } }

public record Employee(int Id, string Name, string Department, decimal Salary) : IEntity;

public class DuplicateIdException(int id) : Exception($"An item with ID {id} already exists.");

public class Repository<T> where T : IEntity
{
    private readonly Dictionary<int, T> _items = new();

    public void Add(T item)
    {
        if (!_items.TryAdd(item.Id, item))
            throw new DuplicateIdException(item.Id);
    }

    public bool Remove(int id) => _items.Remove(id);

    public IEnumerable<T> GetAll() => _items.Values;
}
