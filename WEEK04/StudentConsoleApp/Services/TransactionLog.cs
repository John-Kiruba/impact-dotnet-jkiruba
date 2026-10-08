namespace StudentConsoleApp.Services;

// Reuses encapsulation: the history is append-only from the outside - a
// caller can read it via Entries but can only grow it through
// LogMutation, never clear or rewrite past entries.
public class TransactionLog
{
    private readonly List<string> _entries = new();

    public IReadOnlyList<string> Entries => _entries.AsReadOnly();

    public void LogMutation(string operation, string entityDescription) =>
        _entries.Add($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {operation}: {entityDescription}");
}
