# Pattern Notes (Task 3.9)

Short notes (3–5 lines) and one use case each for eight patterns not directly
implemented in this task's code but relevant to the same subsystem design.

## Builder
Separates the step-by-step construction of a complex object from its final
representation, so the same construction process can produce different
configurations. Useful when an object has many optional parts and
constructor telescoping (many overloaded constructors) becomes unreadable.
**Use case:** Building an `Order` with optional gift-wrap, discount codes,
and delivery instructions via `OrderBuilder.WithItem(...).WithDiscount(...).Build()`.

## Prototype
Creates new objects by cloning an existing, fully-configured instance instead
of building one from scratch, which is cheaper when construction is expensive
or configuration-heavy. The clone can then be tweaked independently of the
original.
**Use case:** Cloning a pre-configured `ShippingProfile` (carrier, packaging
rules, insurance) for every new order of the same type instead of rebuilding it.

## Decorator
Wraps an object to add behavior or responsibilities at runtime without
altering its class or affecting other instances of the same type. Decorators
can be stacked, letting features be composed like layers.
**Use case:** Wrapping a base `Price` calculator with `GiftWrapDecorator` and
`ExpressShippingDecorator` to add cost, applied only to the orders that need them.

## Command
Encapsulates a request (and its parameters) as an object, so it can be
queued, logged, undone, or executed later, decoupling the invoker from the
receiver that performs the action.
**Use case:** Representing "PlaceOrder", "CancelOrder", and "RefundOrder" as
command objects that a queue can retry or an admin panel can undo.

## Template Method
Defines the skeleton of an algorithm in a base class method, deferring
specific steps to subclasses via overridable hooks, so the overall sequence
stays fixed while individual steps vary.
**Use case:** An abstract `ReportGenerator.Generate()` that fixes the steps
(fetch data → format → export), while `PdfReportGenerator` and
`XmlReportGenerator` override only the formatting step.

## Mediator
Centralizes communication between a set of objects in a mediator object, so
those objects don't reference each other directly, reducing tight coupling
between many collaborators.
**Use case:** An `OrderMediator` that lets Inventory, Payment, and Shipping
notify each other of status changes without holding direct references to one another.

## Chain of Responsibility
Passes a request along a chain of handler objects until one of them handles
it, letting multiple objects get a chance to process a request without the
sender knowing which one will.
**Use case:** Validating an incoming `Order` through a chain of handlers —
stock check → fraud check → address check — each able to reject or pass it on.

## State
Lets an object alter its behavior when its internal state changes, by
delegating state-specific behavior to separate state classes instead of
using large conditional blocks.
**Use case:** An `Order` object whose behavior for `Cancel()`/`Ship()` differs
between `PendingState`, `PaidState`, and `ShippedState` classes.
