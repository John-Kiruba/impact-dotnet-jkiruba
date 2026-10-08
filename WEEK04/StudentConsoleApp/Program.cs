using Microsoft.Extensions.DependencyInjection;
using StudentConsoleApp.Controllers;
using StudentConsoleApp.Data;
using StudentConsoleApp.Models;
using StudentConsoleApp.Services;
using StudentConsoleApp.Views;

var services = new ServiceCollection();

// Each repository holds its own in-memory store, so both must be
// Singletons - a Scoped or Transient registration would hand every caller
// a fresh, empty dictionary and "lose" every entity added elsewhere.
services.AddSingleton<IRepository<Student>, InMemoryRepository<Student>>();
services.AddSingleton<IRepository<Teacher>, InMemoryRepository<Teacher>>();

// The services only forward to the repository they're given and keep no
// state of their own, so Scoped is a safe, conventional default. A console
// app only ever has one implicit "scope" for its whole run, but the
// choice documents intent for when this graduates to a per-request host.
services.AddScoped<IStudentService, StudentService>();
services.AddScoped<ITeacherService, TeacherService>();

// Singleton: the log is shared history for the whole run (across both
// entities), not per-call state, so every resolved type must see the same
// instance.
services.AddSingleton<TransactionLog>();

services.AddScoped<StudentView>();
services.AddScoped<TeacherView>();
services.AddScoped<StudentController>();
services.AddScoped<TeacherController>();
services.AddScoped<MainMenuController>();

using var provider = services.BuildServiceProvider();

SeedData(provider.GetRequiredService<IRepository<Student>>(), provider.GetRequiredService<IRepository<Teacher>>());

var mainMenu = provider.GetRequiredService<MainMenuController>();
mainMenu.Run();

static void SeedData(IRepository<Student> students, IRepository<Teacher> teachers)
{
    students.Add(new Student { Name = "Asha Rao", Age = 16, RollNumber = "R-001", Email = "asha@example.com" });
    students.Add(new Student { Name = "Ben Fernandes", Age = 17, RollNumber = "R-002", Email = "ben@example.com" });
    students.Add(new Student { Name = "Chen Wu", Age = 15, RollNumber = "R-003", Email = "chen@example.com" });

    teachers.Add(new Teacher { Name = "Dr. Meera Nair", Designation = "Head of Department", Email = "meera@example.com" });
    teachers.Add(new Teacher { Name = "Prof. Arjun Dev", Designation = "Lecturer", Email = "arjun@example.com" });
}
