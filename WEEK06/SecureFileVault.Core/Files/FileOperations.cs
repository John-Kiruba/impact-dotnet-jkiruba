using System.Text;

namespace SecureFileVault.Core.Files;

// Task 6.1 - FileStream I/O. Every stream is wrapped in `using`, so the
// OS file handle is released even if an exception is thrown halfway.
// Nothing in here calls File.ReadAllBytes: large files are only ever
// touched one fixed-size buffer at a time.
public static class FileOperations
{
    public const int DefaultChunkSize = 4 * 1024; // 4 KB

    public static void WriteText(string path, string text)
    {
        using var stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
        using var writer = new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        writer.Write(text);
    }

    public static void AppendText(string path, string text)
    {
        // FileMode.Append opens (or creates) the file and positions the
        // stream at the end - existing bytes are never rewritten.
        using var stream = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.None);
        using var writer = new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        writer.Write(text);
    }

    public static string ReadText(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return reader.ReadToEnd();
    }

    // Stream-copy using the framework's buffered CopyTo.
    public static void StreamCopy(string sourcePath, string destinationPath)
    {
        using var source = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var destination = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None);
        source.CopyTo(destination);
    }

    // Reads a stream in fixed-size chunks and hands each chunk to the
    // caller. Only `chunkSize` bytes are ever held at once, however big
    // the file. Returns the total number of bytes read.
    public delegate void ChunkHandler(ReadOnlySpan<byte> chunk);

    public static long ReadInChunks(Stream source, ChunkHandler onChunk, int chunkSize = DefaultChunkSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(chunkSize);

        var buffer = new byte[chunkSize];
        long total = 0;
        int read;
        while ((read = source.Read(buffer, 0, buffer.Length)) > 0)
        {
            onChunk(buffer.AsSpan(0, read));
            total += read;
        }

        return total;
    }

    // Chunked copy built on ReadInChunks: the output is byte-for-byte the
    // input, proven in the tests by comparing SHA-256 digests.
    public static long ChunkedCopy(string sourcePath, string destinationPath, int chunkSize = DefaultChunkSize)
    {
        using var source = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read, chunkSize);
        using var destination = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None, chunkSize);
        return ReadInChunks(source, chunk => destination.Write(chunk), chunkSize);
    }

    // Generates a file of random bytes without ever holding it in memory -
    // used to produce the 100 MB+ input for Task 6.12 / the vault.
    public static void GenerateRandomFile(string path, long sizeInBytes, int chunkSize = 1024 * 1024)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(sizeInBytes);

        var buffer = new byte[chunkSize];
        using var destination = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, chunkSize);
        var remaining = sizeInBytes;
        while (remaining > 0)
        {
            var count = (int)Math.Min(buffer.Length, remaining);
            System.Security.Cryptography.RandomNumberGenerator.Fill(buffer.AsSpan(0, count));
            destination.Write(buffer, 0, count);
            remaining -= count;
        }
    }
}
