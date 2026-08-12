# DAY3 — Strategy, Repository+UoW, Adapter/Facade

```
DAY3/
  DAY3.sln
  Task_3_7/   Task_3_7.csproj   Program.cs  IPaymentStrategy.cs  CreditCardPayment.cs  UpiPayment.cs  NetBankingPayment.cs  ShoppingCart.cs
  Task_3_8/   Task_3_8.csproj   Program.cs  IRepository.cs  Student.cs  Course.cs  StudentRepository.cs  CourseRepository.cs  IUnitOfWork.cs  UnitOfWork.cs
  Task_3_9/   Task_3_9.csproj   Program.cs  IXmlReportGenerator.cs  XmlReportAdapter.cs  OrderFacade.cs  NOTES.md
```

## Build / run

```bash
cd DAY3
dotnet build DAY3.sln
dotnet run --project Task_3_7/Task_3_7.csproj
dotnet run --project Task_3_8/Task_3_8.csproj
dotnet run --project Task_3_9/Task_3_9.csproj
```

## What each task demonstrates

- **3.7 — Strategy**: `IPaymentStrategy` with `CreditCardPayment`, `UpiPayment`,
  `NetBankingPayment`. `ShoppingCart.SetPaymentStrategy(...)` swaps behavior at
  runtime with zero changes to `ShoppingCart` itself.
- **3.8 — Repository + Unit of Work**: `IRepository<T>` implemented by
  `StudentRepository` / `CourseRepository`; `IUnitOfWork` exposes both plus
  `Save()`. In-memory today, but this is the exact seam a real DB-backed
  implementation plugs into later (Week 7).
- **3.9 — Adapter + Facade**: `XmlReportAdapter` converts JSON into XML for a
  simulated third-party (XML-only) report generator. `OrderFacade.PlaceOrder()`
  drives Inventory → Payment → Shipping behind one call. `NOTES.md` has the
  8 short pattern write-ups (Builder, Prototype, Decorator, Command, Template
  Method, Mediator, Chain of Responsibility, State).
