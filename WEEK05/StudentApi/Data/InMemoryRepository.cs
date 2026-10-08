using StudentApi.Models;

namespace StudentApi.Data;

// Registered as a Singleton in Program.cs: it owns the in-memory store,
// so a Scoped/Transient (per-request) lifetime would lose every student
// added by a previous request.
public class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
{
    private readonly Dictionary<int, T> _store = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    public IEnumerable<T> GetAll()
    {
        lock (_lock)
            return _store.Values.ToList();
    }

    public T? GetById(int id)
    {
        lock (_lock)
            return _store.GetValueOrDefault(id);
    }

    public void Add(T entity)
    {
        lock (_lock)
        {
            entity.Id = _nextId++;
            _store[entity.Id] = entity;
        }
    }

    public void Update(T entity)
    {
        lock (_lock)
        {
            if (!_store.ContainsKey(entity.Id))
                throw new KeyNotFoundException($"Entity with id {entity.Id} not found.");
            _store[entity.Id] = entity;
        }
    }

    public void Delete(int id)
    {
        lock (_lock)
            _store.Remove(id);
    }
}
