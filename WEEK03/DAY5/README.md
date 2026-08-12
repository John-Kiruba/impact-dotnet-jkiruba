# DAY5 — Interface vs Abstract, Static vs Instance, Sorting

```
DAY5/
  DAY5.sln
  Task_3_13/  Task_3_13.csproj  Program.cs  IPayable.cs  Shape.cs  MathHelper.cs  OrderProcessor.cs  COMPARISON.md
  Task_3_14/  Task_3_14.csproj  Program.cs  Employee.cs  EmployeeNameComparer.cs
  Task_3_15/  Task_3_15.csproj  Program.cs  PATTERNS.md
```

## Build / run

```bash
cd DAY5
dotnet build DAY5.sln
dotnet run --project Task_3_13/Task_3_13.csproj
dotnet run --project Task_3_14/Task_3_14.csproj
dotnet run --project Task_3_15/Task_3_15.csproj
```

## What each task demonstrates

- **3.13 — Interface vs Abstract / Static vs Instance**: `IPayable` (interface
  scenario) vs `Shape` (abstract-class scenario); `MathHelper` (static) vs
  `OrderProcessor` (instance). Full write-up in `COMPARISON.md`.
- **3.14 — Sorting**: `Employee : IComparable<Employee>` sorts by salary via
  default `Sort()`; `EmployeeNameComparer : IComparer<Employee>` sorts the
  same 10 employees by name.
- **3.15 — PATTERNS.md**: maps every pattern from Days 3–5 (plus Observer and
  Factory) to the future week/subsystem it will resurface in.
