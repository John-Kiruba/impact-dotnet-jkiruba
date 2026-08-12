namespace Task_3_8;

// In-memory implementation today; the interface is the seam a real DB-backed
// repository (EF Core, Dapper, etc.) will plug into later without touching callers.
public class StudentRepository : IRepository<Student>
{
    private readonly Dictionary<int, Student> _store = new();
    private int _nextId = 1;

    public IEnumerable<Student> GetAll() => _store.Values;

    public Student? GetById(int id) => _store.GetValueOrDefault(id);

    public void Add(Student entity)
    {
        entity.Id = _nextId++;
        _store[entity.Id] = entity;
    }

    public void Update(Student entity)
    {
        if (!_store.ContainsKey(entity.Id))
            throw new KeyNotFoundException($"Student {entity.Id} not found.");
        _store[entity.Id] = entity;
    }

    public void Delete(int id) => _store.Remove(id);
}
