// Task 3.2 TempFileManager creating a temp file in the ctor, deleting it in Dispose();
//  use with using; add finalizer + GC.SuppressFinalize() with a comment on why both exist. 
// ✓ Done when: the file exists inside the using block and is gone after it

namespace Program
{

    class TempFileManager : IDisposable
    {
        public readonly string _tempFilePath;
        public bool _disposed;

        public string GetTempFilePath => _tempFilePath;

        public TempFileManager()
        {
            _tempFilePath = Path.GetTempFileName();
        }
        public void Dispose()
        {
            Dispose(true);

            // Prevents the finalizer from running if cleanup has already
            // been performed explicitly via Dispose().
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool isDisposed)
        {
            if (_disposed)
            {
                return;
            }

            if (File.Exists(_tempFilePath))
            {
                File.Delete(_tempFilePath);
            }
            _disposed = true;
        }
        // Finalizer acts as a safety net in case Dispose() was not called.
        // It allows unmanaged/resource cleanup to still occur eventually.
        ~TempFileManager()
        {
            Dispose(false);
        }
    }
    class Program
    {
        static void Main()
        {
            string path;
            using (var tfm = new TempFileManager())
            {
                path = tfm.GetTempFilePath;
                Console.WriteLine($"File exists inside using: {File.Exists(path)}");
            }
            Console.WriteLine($"File exits after using: {File.Exists(path)}");

        }
    }
}