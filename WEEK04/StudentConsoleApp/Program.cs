using Microsoft.Extensions.DependencyInjection;
using StudentConsoleApp.Controllers;
using StudentConsoleApp.Data;
using StudentConsoleApp.Models;
using StudentConsoleApp.Services;
using StudentConsoleApp.Views;

// Two composition roots that build the exact same object graph:
//   dotnet run                -> Task 4.8, Microsoft DI container (default)
//   dotnet run -- --manual    -> Task 4.7, manual DI wired by hand
// Both end in MainMenuController.Run(), so the app behaves identically.
var mainMenu = args.Contains("--manual")
    ? ComposeManually()
    : ComposeWithContainer();

mainMenu.Run();

// ---------------------------------------------------------------------
// Task 4.7 - Manual DI: new up repo -> service -> controller by hand.
// ---------------------------------------------------------------------
static MainMenuController ComposeManually()
{
    // To swap the repository implementation, change only this one line -
    // the service, view and controller never know which one is in use:
    IRepository<Student> studentRepository = new InMemoryRepository<Student>();
    // IRepository<Student> studentRepository = new SortedByNameInMemoryRepository<Student>();

    IRepository<Teacher> teacherRepository = new InMemoryRepository<Teacher>();
    var transactionLog = new TransactionLog();

    IStudentService studentService = new StudentService(studentRepository, transactionLog);
    ITeacherService teacherService = new TeacherService(teacherRepository, transactionLog);

    var studentController = new StudentController(studentService, new StudentView(), transactionLog);
    var teacherController = new TeacherController(teacherService, new TeacherView(), transactionLog);

    SeedData(studentRepository, teacherRepository);
    return new MainMenuController(studentController, teacherController);
}

// ---------------------------------------------------------------------
// Task 4.8 - Microsoft DI container.
// ---------------------------------------------------------------------
static MainMenuController ComposeWithContainer()
{
    var services = new ServiceCollection();

    // Each repository holds its own in-memory store, so both must be
    // Singletons - a Scoped or Transient registration would hand every
    // caller a fresh, empty dictionary and "lose" every entity added
    // elsewhere. Registered as the open generic IRepository<> so any
    // entity type resolves without a new line here.
    services.AddSingleton(typeof(IRepository<>), typeof(InMemoryRepository<>));

    // The services only forward to the repository they're given and keep
    // no state of their own, so Scoped is a safe, conventional default. A
    // console app only ever has one implicit "scope" for its whole run,
    // but the choice documents intent for when this graduates to a
    // per-request host (Week 5). Transient would also work - it just
    // creates more throwaway instances for no benefit.
    services.AddScoped<IStudentService, StudentService>();
    services.AddScoped<ITeacherService, TeacherService>();

    // Singleton: the log is shared history for the whole run (across both
    // entities), not per-call state, so every resolved type must see the
    // same instance.
    services.AddSingleton<TransactionLog>();

    services.AddScoped<StudentView>();
    services.AddScoped<TeacherView>();
    services.AddScoped<StudentController>();
    services.AddScoped<TeacherController>();
    services.AddScoped<MainMenuController>();

    // Not disposed: the provider lives for the whole process, and it holds
    // nothing that needs deterministic cleanup.
    var provider = services.BuildServiceProvider();

    SeedData(provider.GetRequiredService<IRepository<Student>>(), provider.GetRequiredService<IRepository<Teacher>>());
    return provider.GetRequiredService<MainMenuController>();
}

static void SeedData(IRepository<Student> students, IRepository<Teacher> teachers)
{
    students.Add(new Student { Name = "Asha Rao", Age = 16, RollNumber = "R-001", Email = "asha@example.com" });
    students.Add(new Student { Name = "Ben Fernandes", Age = 17, RollNumber = "R-002", Email = "ben@example.com" });
    students.Add(new Student { Name = "Chen Wu", Age = 15, RollNumber = "R-003", Email = "chen@example.com" });

    teachers.Add(new Teacher { Name = "Dr. Meera Nair", Designation = "Head of Department", Email = "meera@example.com" });
    teachers.Add(new Teacher { Name = "Prof. Arjun Dev", Designation = "Lecturer", Email = "arjun@example.com" });
}
