using Microsoft.Extensions.DependencyInjection;
using StudentConsoleApp.Controllers;
using StudentConsoleApp.Data;
using StudentConsoleApp.Models;
using StudentConsoleApp.Services;
using StudentConsoleApp.Views;

var services = new ServiceCollection();

// The repository holds the in-memory store itself, so it must be a
// Singleton - a Scoped or Transient registration would hand every caller
// a fresh, empty dictionary and "lose" every student added elsewhere.
services.AddSingleton<IRepository<Student>, InMemoryRepository<Student>>();

// The service only forwards to the repository it's given and keeps no
// state of its own, so Scoped is a safe, conventional default. A console
// app only ever has one implicit "scope" for its whole run, but the
// choice documents intent for when this graduates to a per-request host.
services.AddScoped<IStudentService, StudentService>();

// Singleton: the log is shared history for the whole run, not per-call
// state, so every resolved service/controller must see the same instance.
services.AddSingleton<TransactionLog>();

services.AddScoped<StudentView>();
services.AddScoped<StudentController>();

using var provider = services.BuildServiceProvider();

SeedData(provider.GetRequiredService<IRepository<Student>>());

var controller = provider.GetRequiredService<StudentController>();
controller.Run();

static void SeedData(IRepository<Student> repository)
{
    repository.Add(new Student { Name = "Asha Rao", Age = 16, RollNumber = "R-001", Email = "asha@example.com" });
    repository.Add(new Student { Name = "Ben Fernandes", Age = 17, RollNumber = "R-002", Email = "ben@example.com" });
    repository.Add(new Student { Name = "Chen Wu", Age = 15, RollNumber = "R-003", Email = "chen@example.com" });
}
