namespace StudentConsoleApp.Controllers;

// Orchestration only: picks which entity's controller to run. It holds no
// business rules and renders nothing itself beyond the top-level choice.
public class MainMenuController
{
    private readonly StudentController _studentController;
    private readonly TeacherController _teacherController;

    public MainMenuController(StudentController studentController, TeacherController teacherController)
    {
        _studentController = studentController;
        _teacherController = teacherController;
    }

    public void Run()
    {
        var running = true;
        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("==== Student Console App ====");
            Console.WriteLine("1. Manage students");
            Console.WriteLine("2. Manage teachers");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");

            switch (Console.ReadLine())
            {
                case "1":
                    _studentController.Run();
                    break;
                case "2":
                    _teacherController.Run();
                    break;
                case "0":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Unrecognized option.");
                    break;
            }
        }
    }
}
