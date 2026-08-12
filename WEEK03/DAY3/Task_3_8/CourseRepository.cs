namespace Task_3_8;

public class CourseRepository : IRepository<Course>
{
    private readonly Dictionary<int, Course> _store = new();
    private int _nextId = 1;

    public IEnumerable<Course> GetAll() => _store.Values;

    public Course? GetById(int id) => _store.GetValueOrDefault(id);

    public void Add(Course entity)
    {
        entity.Id = _nextId++;
        _store[entity.Id] = entity;
    }

    public void Update(Course entity)
    {
        if (!_store.ContainsKey(entity.Id))
            throw new KeyNotFoundException($"Course {entity.Id} not found.");
        _store[entity.Id] = entity;
    }

    public void Delete(int id) => _store.Remove(id);
}
