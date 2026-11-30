using StudentConsoleApp.Models;

namespace StudentConsoleApp.Views;

// Presentation only: formats and reads console I/O. No validation, no
// business rules, no direct access to the repository or service.
public class StudentView
{
    public int ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("==== Student Management ====");
        Console.WriteLine("1. List students");
        Console.WriteLine("2. Add student");
        Console.WriteLine("3. Update student");
        Console.WriteLine("4. Delete student");
        Console.WriteLine("5. View transaction log");
        Console.WriteLine("0. Back");
        Console.Write("Choose an option: ");

        return int.TryParse(Console.ReadLine(), out var choice) ? choice : -1;
    }

    public void PrintStudents(IEnumerable<Student> students)
    {
        var list = students.ToList();
        if (list.Count == 0)
        {
            Console.WriteLine("(no students)");
            return;
        }

        Console.WriteLine($"{"Id",-4} {"Name",-20} {"Age",-4} {"Roll",-10} {"Email",-25}");
        foreach (var s in list)
            Console.WriteLine($"{s.Id,-4} {s.Name,-20} {s.Age,-4} {s.RollNumber,-10} {s.Email,-25}");
    }

    public Student PromptForStudent()
    {
        Console.Write("Name: ");
        var name = Console.ReadLine() ?? string.Empty;

        Console.Write("Age: ");
        int.TryParse(Console.ReadLine(), out var age);

        Console.Write("Roll number: ");
        var roll = Console.ReadLine() ?? string.Empty;

        Console.Write("Email: ");
        var email = Console.ReadLine() ?? string.Empty;

        return new Student { Name = name, Age = age, RollNumber = roll, Email = email };
    }

    public int PromptForId()
    {
        Console.Write("Student id: ");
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
