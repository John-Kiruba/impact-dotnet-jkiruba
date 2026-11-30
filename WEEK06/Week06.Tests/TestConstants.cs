namespace Week06.Tests;

internal static class TestConstants
{
    // The course minimum. Tests use it instead of the 600k production
    // default so the suite stays fast; behaviour is identical.
    public const int FastIterations = 100_000;
}

// Creates a unique temp directory per test and removes it afterwards.
internal sealed class TempDir : IDisposable
{
    public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "week06-tests-" + Guid.NewGuid().ToString("N"));

    public TempDir() => Directory.CreateDirectory(Path);

    public string File(string name) => System.IO.Path.Combine(Path, name);

    public void Dispose()
    {
        try { Directory.Delete(Path, recursive: true); } catch (IOException) { }
    }
}
