# Week 3 — Days 3–5

Each day is its own folder with its own `.sln` linking that day's task
projects (one console app per task).

```
DAY3/   DAY3.sln   Task_3_7/  Task_3_8/  Task_3_9/
DAY4/   DAY4.sln   Task_3_10/ Task_3_11/ Task_3_12/
DAY5/   DAY5.sln   Task_3_13/ Task_3_14/ Task_3_15/
```

Requires the .NET 8 SDK. From each day's folder:

```bash
dotnet build DAY<N>.sln
dotnet run --project Task_3_x/Task_3_x.csproj
```

See the `README.md` inside each `DAY*` folder for what that day's tasks
demonstrate.
