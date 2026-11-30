using System.Security.Cryptography;
using SecureFileVault.Core.Files;

namespace Week06.Tests.Core;

public class FileOperationsTests
{
    [Fact]
    public void WriteAppendRead_RoundTrips()
    {
        using var dir = new TempDir();
        var path = dir.File("a.txt");

        FileOperations.WriteText(path, "line 1\n");
        FileOperations.AppendText(path, "line 2\n");

        Assert.Equal("line 1\nline 2\n", FileOperations.ReadText(path));
    }

    [Fact]
    public void WriteText_Overwrites()
    {
        using var dir = new TempDir();
        var path = dir.File("a.txt");

        FileOperations.WriteText(path, "first");
        FileOperations.WriteText(path, "second");

        Assert.Equal("second", FileOperations.ReadText(path));
    }

    [Fact]
    public void StreamCopy_ProducesIdenticalFile()
    {
        using var dir = new TempDir();
        FileOperations.WriteText(dir.File("src.txt"), "copy me");

        FileOperations.StreamCopy(dir.File("src.txt"), dir.File("dst.txt"));

        Assert.Equal("copy me", FileOperations.ReadText(dir.File("dst.txt")));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(4096)]
    [InlineData(4097)]
    [InlineData(1_000_003)]
    public void ChunkedCopy_ReproducesFileByteForByte(int size)
    {
        using var dir = new TempDir();
        var src = dir.File("src.bin");
        var dst = dir.File("dst.bin");
        FileOperations.GenerateRandomFile(src, size);

        var copied = FileOperations.ChunkedCopy(src, dst);

        Assert.Equal(size, copied);
        Assert.Equal(SHA256.HashData(File.OpenRead(src)), SHA256.HashData(File.OpenRead(dst)));
    }

    [Fact]
    public void ReadInChunks_NeverHandsOutMoreThanChunkSize()
    {
        var data = RandomNumberGenerator.GetBytes(4096 * 3 + 10);
        var sizes = new List<int>();

        var total = FileOperations.ReadInChunks(new MemoryStream(data), chunk => sizes.Add(chunk.Length));

        Assert.Equal(data.Length, total);
        Assert.All(sizes, s => Assert.InRange(s, 1, FileOperations.DefaultChunkSize));
        Assert.Equal(data.Length, sizes.Sum());
    }

    [Fact]
    public void ReadInChunks_InvalidChunkSize_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            FileOperations.ReadInChunks(new MemoryStream(), _ => { }, chunkSize: 0));
    }

    [Fact]
    public void GenerateRandomFile_HasRequestedSize_AndRejectsNegative()
    {
        using var dir = new TempDir();
        var path = dir.File("r.bin");

        FileOperations.GenerateRandomFile(path, 2_500_000);

        Assert.Equal(2_500_000, new FileInfo(path).Length);
        Assert.Throws<ArgumentOutOfRangeException>(() => FileOperations.GenerateRandomFile(path, -1));
    }
}
