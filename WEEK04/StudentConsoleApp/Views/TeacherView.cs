using StudentConsoleApp.Models;

namespace StudentConsoleApp.Views;

// Presentation only, mirroring StudentView: formats and reads console I/O,
// no validation, no business rules.
public class TeacherView
{
    public int ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("==== Teacher Management ====");
        Console.WriteLine("1. List teachers");
        Console.WriteLine("2. Add teacher");
        Console.WriteLine("3. Update teacher");
        Console.WriteLine("4. Delete teacher");
        Console.WriteLine("5. View transaction log");
        Console.WriteLine("0. Back");
        Console.Write("Choose an option: ");

        return int.TryParse(Console.ReadLine(), out var choice) ? choice : -1;
    }

    public void PrintTeachers(IEnumerable<Teacher> teachers)
    {
        var list = teachers.ToList();
        if (list.Count == 0)
        {
            Console.WriteLine("(no teachers)");
            return;
        }

        Console.WriteLine($"{"Id",-4} {"Name",-20} {"Designation",-15} {"Email",-25}");
        foreach (var t in list)
            Console.WriteLine($"{t.Id,-4} {t.Name,-20} {t.Designation,-15} {t.Email,-25}");
    }

    public Teacher PromptForTeacher()
    {
        Console.Write("Name: ");
        var name = Console.ReadLine() ?? string.Empty;

        Console.Write("Designation: ");
        var designation = Console.ReadLine() ?? string.Empty;

        Console.Write("Email: ");
        var email = Console.ReadLine() ?? string.Empty;

        return new Teacher { Name = name, Designation = designation, Email = email };
    }

    public int PromptForId()
    {
        Console.Write("Teacher id: ");
        int.TryParse(Console.ReadLine(), out var id);
        return id;
    }

    public void PrintTransactionLog(IEnumerable<string> entries)
    {
        var list = entries.ToList();
        if (list.Count == 0)
        {
            Console.WriteLine("(no transactions yet)");
            return;
        }

        foreach (var entry in list)
            Console.WriteLine(entry);
    }

    public void ShowMessage(string message) => Console.WriteLine(message);
}
