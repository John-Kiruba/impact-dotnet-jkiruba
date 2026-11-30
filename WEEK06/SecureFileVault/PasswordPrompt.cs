namespace SecureFileVault;

// Reads a password without echoing it. When stdin is redirected (scripts,
// CI), it falls back to reading one line so the tool can still be piped.
internal static class PasswordPrompt
{
    public static string Read(string prompt)
    {
        Console.Write(prompt);
        if (Console.IsInputRedirected)
        {
            var line = Console.ReadLine() ?? string.Empty;
            Console.WriteLine();
            return line;
        }

        var chars = new List<char>();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
                break;
            if (key.Key == ConsoleKey.Backspace)
            {
                if (chars.Count > 0)
                    chars.RemoveAt(chars.Count - 1);
                continue;
            }
            if (!char.IsControl(key.KeyChar))
                chars.Add(key.KeyChar);
        }

        Console.WriteLine();
        return new string(chars.ToArray());
    }
}
