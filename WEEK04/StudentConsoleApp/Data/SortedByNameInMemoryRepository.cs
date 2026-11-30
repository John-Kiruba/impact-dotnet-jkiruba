using StudentConsoleApp.Models;

namespace StudentConsoleApp.Data;

// A second IRepository<T> implementation purely to prove the manual DI in
// Program.cs can swap repositories by changing one line: GetAll() returns
// entities ordered by name instead of insertion order, everything else is
// identical to InMemoryRepository<T>.
public class SortedByNameInMemoryRepository<T> : IRepository<T> where T : class, IEntity, INamed
{
    private readonly Dictionary<int, T> _store = new();
    private int _nextId = 1;

    public IEnumerable<T> GetAll() => _store.Values.OrderBy(e => e.Name);

    public T? GetById(int id) => _store.GetValueOrDefault(id);

    public void Add(T entity)
    {
        entity.Id = _nextId++;
        _store[entity.Id] = entity;
    }

    public void Update(T entity)
    {
        if (!_store.ContainsKey(entity.Id))
            throw new KeyNotFoundException($"Entity with id {entity.Id} not found.");
        _store[entity.Id] = entity;
    }

    public void Delete(int id) => _store.Remove(id);
}
