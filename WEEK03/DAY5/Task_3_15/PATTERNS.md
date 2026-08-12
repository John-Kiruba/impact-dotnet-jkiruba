# PATTERNS.md — Pattern → Future Week Mapping

This maps every pattern touched during Day 3 to where it will resurface later
in the course.

| Pattern | Implemented in | Where it appears later |
|---|---|---|
| **Strategy** | Task 3.7 — `IPaymentStrategy` swapped at runtime in `ShoppingCart` | Runtime algorithm/behavior choices — e.g., choosing a pricing rule, a shipping-cost calculator, or an auth scheme per request. |
| **Repository** | Task 3.8 — `IRepository<T>`, `StudentRepository`, `CourseRepository` | **Data layer (Week 7)** — the exact seam every persistence approach (EF Core, Dapper, raw ADO.NET) plugs into without changing calling code. |
| **Unit of Work** | Task 3.8 — `IUnitOfWork` wrapping both repositories + `Save()` | **Data layer (Week 7)** — becomes a thin wrapper over `DbContext.SaveChanges()` / an explicit transaction when a real database is introduced. |
| **Adapter** | Task 3.9 — `XmlReportAdapter` (JSON → XML) | Integrating third-party services with mismatched interfaces — e.g., wrapping an external payment gateway SDK or a legacy API behind our own interface. |
| **Facade** | Task 3.9 — `OrderFacade.PlaceOrder()` coordinating Inventory/Payment/Shipping | **Service layer / capstone** — a single application-service entry point (e.g., `CheckoutService`) that hides multi-subsystem orchestration from controllers. |
| **Builder** | Notes only (Task 3.9) | Constructing complex objects with many optional parts — e.g., an `OrderBuilder` or a fluent HTTP request builder used in later API-client work. |
| **Prototype** | Notes only (Task 3.9) | Cloning pre-configured objects cheaply — e.g., duplicating a `ShippingProfile` or a report template instead of rebuilding it from scratch. |
| **Decorator** | Notes only (Task 3.9) | Layering optional behavior at runtime — e.g., stacking caching, logging, or retry behavior around a service call in later middleware/pipeline work. |
| **Command** | Notes only (Task 3.9) | Queueing, logging, and undoing actions — e.g., background job processing or an undoable action history in the capstone's admin tools. |
| **Template Method** | Notes only (Task 3.9) | Fixed algorithm skeleton with varying steps — e.g., a base `ReportGenerator.Generate()` overridden by `PdfReportGenerator`/`XmlReportGenerator`. |
| **Mediator** | Notes only (Task 3.9) | Decoupling communication between collaborators — e.g., an `OrderMediator` coordinating Inventory/Payment/Shipping without them referencing each other. |
| **Chain of Responsibility** | Notes only (Task 3.9) | Multi-step validation/processing pipelines — e.g., request validation middleware (auth → rate-limit → business-rule checks) in Week 6+ web work. |
| **State** | Notes only (Task 3.9) | Objects whose behavior changes with internal state — e.g., an `Order` moving through `Pending` → `Paid` → `Shipped` states in the capstone's order workflow. |
| **Observer** | Not yet implemented | **Events (later in Day 3/Week 4)** — event-driven notifications, e.g., notifying Shipping and Email services when an order's state changes. |
| **Factory** | Not yet implemented | **Service creation** — centralizing object/service instantiation, e.g., a `PaymentStrategyFactory` that picks `CreditCardPayment`/`UpiPayment`/`NetBankingPayment` based on user input, feeding directly into Task 3.7's Strategy pattern. |
| **Interface vs Abstract Class** | Task 3.13 | **Architecture decisions throughout** — deciding contracts (`IRepository<T>`, `IPayable`) vs shared base implementations (`Shape`) across every later layer. |

## Summary
Every pattern used in Day 3 has a concrete home later in the course: Repository
and Unit of Work become the real data-access layer in Week 7, Strategy and
Factory combine to drive runtime service selection, Facade becomes the
capstone's service layer, and the remaining patterns (Builder, Prototype,
Decorator, Command, Template Method, Mediator, Chain of Responsibility, State,
Observer) reappear as the object model, event handling, and request pipelines
grow more complex in later weeks.
