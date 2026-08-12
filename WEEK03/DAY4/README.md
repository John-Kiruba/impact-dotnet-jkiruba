# DAY4 — TPL, Reflection, Attributes

```
DAY4/
  DAY4.sln
  Task_3_10/  Task_3_10.csproj  Program.cs
  Task_3_11/  Task_3_11.csproj  Program.cs  Invoice.cs
  Task_3_12/  Task_3_12.csproj  Program.cs  MaxLengthAttribute.cs  User.cs  AttributeValidator.cs
```

## Build / run

```bash
cd DAY4
dotnet build DAY4.sln
dotnet run --project Task_3_10/Task_3_10.csproj
dotnet run --project Task_3_11/Task_3_11.csproj
dotnet run --project Task_3_12/Task_3_12.csproj
```

## What each task demonstrates

- **3.10 — TPL timing**: times 100 simulated 100ms operations via sequential
  `foreach`, raw `Thread`, `Task.Run`, and `Parallel.ForEach`, printing a
  comparison table. `Parallel.ForEach` comes out measurably faster than the
  sequential baseline.
- **3.11 — Reflection**: reflects over `Invoice` (class name, properties,
  methods, constructors), then builds an instance and sets a property purely
  via `Activator.CreateInstance` + `PropertyInfo.SetValue`.
- **3.12 — Custom attribute validator**: `[MaxLength(10)]` on `User.Name`;
  `AttributeValidator.Validate(...)` reflects over the attribute and warns
  when the value exceeds the limit.
