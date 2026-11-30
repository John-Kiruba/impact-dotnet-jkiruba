namespace StudentConsoleApp.Data;

// Reused from Week 3's Repository pattern: storage behind an interface so
// the in-memory implementation can later be swapped for a DB-backed one
// without the service or controller changing.
public interface IRepository<T> where T : class
{
    IEnumerable<T> GetAll();
    T? GetById(int id);
    void Add(T entity);
    void Update(T entity);
    void Delete(int id);
}
