using SecureLoginApi.Models;

namespace SecureLoginApi.Services;

public interface IStudentRecordStore
{
    IReadOnlyList<StudentRecord> GetAll();
    StudentRecord? UpdateScore(int id, int score);
}

// A tiny in-memory list, just enough for one read endpoint and one
// Teacher-only write endpoint. Singleton, so it's locked against concurrent requests.
public class StudentRecordStore : IStudentRecordStore
{
    private readonly object _lock = new();
    private readonly List<StudentRecord> _records =
    [
        new() { Id = 1, Name = "Asha Rao", Score = 72 },
        new() { Id = 2, Name = "Ben Fernandes", Score = 64 },
        new() { Id = 3, Name = "Chen Wu", Score = 88 },
    ];

    public IReadOnlyList<StudentRecord> GetAll()
    {
        lock (_lock)
            return _records.Select(r => new StudentRecord { Id = r.Id, Name = r.Name, Score = r.Score }).ToList();
    }

    public StudentRecord? UpdateScore(int id, int score)
    {
        lock (_lock)
        {
            var record = _records.FirstOrDefault(r => r.Id == id);
            if (record is null)
                return null;

            record.Score = score;
            return new StudentRecord { Id = record.Id, Name = record.Name, Score = record.Score };
        }
    }
}
