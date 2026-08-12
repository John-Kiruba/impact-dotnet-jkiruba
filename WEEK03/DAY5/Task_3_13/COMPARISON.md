# Interface vs Abstract Class

| Aspect | Interface | Abstract Class |
|---|---|---|
| **Inheritance** | A class can implement *any number* of interfaces. Used for "can-do" capabilities that cut across unrelated type hierarchies. | A class can inherit from only *one* abstract class (single inheritance). Used for "is-a" relationships within one family of types. |
| **State** | Cannot hold instance fields (only members like properties/methods/events as contract). No shared state between implementers. | Can hold instance fields and fully implemented properties, so common state can live in the base class once. |
| **Constructors** | No constructors — an interface is never instantiated and has nothing to initialize. | Can have constructors (called via `base(...)`), used to initialize shared state that every derived type needs. |
| **Versioning** | Historically, adding a member to an interface breaks every implementer (they must all implement it). C# 8+ default interface methods soften this, but it's still considered risky for public contracts. | Adding a new *virtual* method with a default implementation to an abstract class does not break existing derived classes — they simply inherit the default. Safer to version. |

## Scenario favoring an interface
`IPayable` (Task 3.13): `Employee` and `Vendor` are unrelated classes with no
shared implementation or state. They only need to agree that both can
`CalculatePayment()`. Forcing them into a common abstract base class would
create an artificial "is-a" relationship that doesn't exist in the domain.
An interface expresses exactly the capability needed, nothing more.

## Scenario favoring an abstract class
`Shape` (Task 3.13): `Circle` and `Rectangle` genuinely share a concept
(`Name`) and a piece of reusable logic (`Describe()`), while only `Area()`
differs per shape. An abstract class lets that shared state and behavior
live in one place instead of being duplicated in every implementer, which
an interface cannot provide.

---

# Static vs Instance

`MathHelper` (`Factorial`, `IsPrime`, `GCD`) is **static** because these are
pure, stateless utility functions: given the same input they always return
the same output, they hold no data between calls, and there is no reason to
ever have more than one "version" of them. Static keeps call sites simple —
`MathHelper.GCD(48, 18)` — with no object to construct.

`OrderProcessor` is **instance-based** because each processor accumulates
its own state (a running list of line items) across multiple calls, and
different processors can be configured differently (e.g., a per-instance
`DiscountRate`). Two `OrderProcessor` instances can exist at the same time
with completely independent state — something a static class cannot express,
since static members are shared across the whole application.
