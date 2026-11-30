using System.Reflection;
using Microsoft.OpenApi.Models;
using StudentApi.Data;
using StudentApi.Models;
using StudentApi.Services;

// Program.cs is the composition root. Middleware pipeline order:
//   1. UseSwagger/UseSwaggerUI - serves the OpenAPI doc + Swagger UI (dev only)
//   2. UseHttpsRedirection     - redirects http:// requests to https://
//   3. UseAuthorization        - would check auth if any endpoint required it
//                                (none does - this API is unsecured on purpose)
//   4. MapControllers          - routes the request to a controller action
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Student API", Version = "v1" });

    // Pulls the /// comments on the controllers into Swagger, so the
    // search endpoint and every status code are documented in the UI.
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile));
});

// The repository owns the in-memory store, so it must be a Singleton - a
// Scoped (per-request) lifetime would hand every request a fresh, empty
// dictionary and "lose" every student added by an earlier request.
builder.Services.AddSingleton<IRepository<Student>, InMemoryRepository<Student>>();
builder.Services.AddSingleton<IRepository<Teacher>, InMemoryRepository<Teacher>>();

// The services only forward to the repository they're given and keep no
// state of their own, so Scoped (one instance per HTTP request) is the
// conventional, safe default.
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<ITeacherService, TeacherService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Exposes the implicit Program class to WebApplicationFactory<Program> in
// the integration tests.
public partial class Program { }
