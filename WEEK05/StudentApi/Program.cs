// Day 1: project anatomy. Program.cs is the composition root - it builds
// the app, registers services, then configures the middleware pipeline
// that every request passes through in order:
//   1. UseHttpsRedirection - redirects http:// requests to https://
//   2. UseAuthorization    - would check auth if any endpoint required it
//   3. MapControllers      - routes the request to a controller action
// Swagger/OpenAPI is enabled on Day 4 once there's a real API to document.
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
