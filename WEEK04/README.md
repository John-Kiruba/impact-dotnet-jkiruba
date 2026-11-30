# Week 4 — Student Console App (Model/View/Controller/Service/Repository)

Layered console app: `/Models /Views /Controllers /Services /Data`, no
auth, no database (in-memory only).

```
WEEK04/
  WEEK04.sln
  StudentConsoleApp/
    Models/        Student, Teacher, IEntity, INamed - data only
    Views/         StudentView, TeacherView - console rendering only
    Controllers/   MainMenuController, StudentController, TeacherController
    Services/      IStudentService/StudentService, ITeacherService/TeacherService,
                   ServiceResult, TransactionLog - all business rules
    Data/          IRepository<T>, InMemoryRepository<T>,
                   SortedByNameInMemoryRepository<T>
    Program.cs     composition root - Microsoft DI container wiring
  StudentConsoleApp.Tests/   xUnit + Moq, targets the service layer
```

```bash
dotnet build WEEK04.sln
dotnet run --project StudentConsoleApp/StudentConsoleApp.csproj
dotnet test WEEK04.sln
```

## Layer responsibilities

- **Model** — `Student`/`Teacher` hold data and only the validation that
  protects their own invariants (`Student.Age` must be 5–100); no console
  or list code.
- **View** — `StudentView`/`TeacherView` format console output and read
  input; zero business `if` statements, no access to the service or
  repository.
- **Controller** — reads the menu choice, calls the service, hands the
  result to the view; never formats output, never touches the repository.
- **Service** — `StudentService`/`TeacherService` own every business rule
  (no duplicate roll numbers/emails, no empty names, result objects
  instead of exceptions) and the transaction log.
- **Repository** — `IRepository<T>`/`InMemoryRepository<T>` hide storage
  behind an interface a real database could later implement with nothing
  else in the app changing.

## Why does the View not contain business logic?

The view's only job is turning data into console output and console
input into plain values — it has no way to know *why* a roll number is
invalid or *what* age range is acceptable, and it shouldn't need to: that
knowledge lives in one place (the service) so a rule only ever has to be
changed once. If the view duplicated even one rule (say, re-checking
`Age >= 5`), the model, service and view could drift out of sync, and the
service's unit tests would stop being a reliable guarantee of the app's
actual behaviour — a passing service test could still ship a UI that
contradicts it. Keeping the view free of rules also means swapping it
(console today, a Web API controller in Week 5) only ever requires a new
presentation layer, not a re-implementation of what's "valid."

## Dependency injection

- `IRepository<Student>` / `IRepository<Teacher>` / `TransactionLog` are
  **Singletons** — each repository owns the in-memory store itself (a
  Scoped/Transient registration would hand every caller a fresh, empty
  dictionary), and the log is one shared history for the whole run.
- `IStudentService` / `ITeacherService` / the views / the controllers are
  **Scoped** — they hold no state of their own, so Scoped is the safe,
  conventional default; a console app only has one implicit scope for its
  whole run, but the choice documents intent for a future per-request host.
- Program.cs keeps **both** composition roots side by side, building the
  same object graph:
  - `dotnet run --project StudentConsoleApp -- --manual` — Task 4.7 manual
    DI (repo → service → controller new-ed up by hand). Swapping to
    `SortedByNameInMemoryRepository<T>` is a one-line change and nothing
    else moves.
  - `dotnet run --project StudentConsoleApp` — Task 4.8 Microsoft DI
    container (`IRepository<>` registered as an open generic), which runs
    identically to the manual version.

## Test coverage

`dotnet test --collect:"XPlat Code Coverage"` against
`StudentConsoleApp.Tests`, measured on the service + model layer per the
Week-4 testing focus:

| Class | Line coverage |
|---|---|
| `StudentService` | 86% |
| `TeacherService` | 95% |
| `ServiceResult` / `ServiceResult<T>` | 89–91% |
| `TransactionLog` | 100% |
| `Student` model | 100% |
| `Teacher` model | 100% |

All comfortably clear the ≥80% target. Views and controllers are thin by
design (per the brief) and are not coverage targets this week.
