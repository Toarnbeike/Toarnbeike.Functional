# Failure Types

A `Failure` represents an error state in a `Result` or `Result<TValue>`. It is a closed record type, meaning it cannot be inherited or extended. 
This design choice ensures that failures are explicit and predictable, avoiding the complexities of inheritance hierarchies.

For custom failure scenarios, it is recommended to create new `Failure` types that inherit from one of the existing base types, such as `DomainFailure` or `SystemFailure`. This allows for clear categorization and handling of different failure cases.

A `Failure` always represents a single, atomic error state.

Some `Failures`(such as the `AggregateFailure`) may contain multiple failures, but only as a read-only snapshot, not as part of the result composition model.

## Content

1. [Failure overview](#failure-overview)
   1. [ValidationFailure](#validationfailure)
   1. [DomainFailure](#domainfailure)
   1. [ExceptionFailure](#exceptionfailure)
   1. [SystemFailure](#systemfailure)
   1. [AggregateFailure](#aggregatefailure)
1. [Design notes](#design-notes)

---

## Failure overview

| Failure                                    | Properties               | Description                                    |
|--------------------------------------------|--------------------------|------------------------------------------------|
| [`ValidationFailure`](#validationfailure)  |	Parameter, Message      | Validation failure for the specified parameter |
| [`DomainFailure`](#domainfailure)          |	Message                 | Business logic failure                         |
| [`ExceptionFailure`](#exceptionfailure)    |	Exception               | Caught or unhandled exception                  |
| [`SystemFailure`](#systemfailure)          |	Message                 | Failure on system or external system level     |
| [`AggregateFailure`](#aggregatefailure)    |	`IEnumerable<Failure>`  | Snapshot of multiple failures from aggregation |

---

### ValidationFailure

Represents a single validation error for a specific property.

```csharp
new ValidationFailure("Email", "Email address is invalid");
```
Use this type for:

- input validation
- domain validation rules

Each instance represents **one validation issue**.

---

### DomainFailure

Represents a business logic failure.

```csharp
new DomainFailure("Order can not be processed when the order is already shipped");
```
Use this type for:

- business logic validation
- domain rules

It is recommended to create more specific failure types for different business logic scenarios.

---

### ExceptionFailure
Wraps an exception that occurred during execution.
``` csharp
try
{
    // ...
}
catch (Exception ex)
{
    return new ExceptionFailure(ex);
}
```
This type is typically used by `Result.Try(...)`-style APIs to convert exceptions into failures.

The original exception is preserved for debugging purposes.

---

### SystemFailure

Represents a single failure on the system or external system level.

```csharp
new SystemFailure("Database connection failed");
```
Use this type for:

- system errors
- external service failures

Depending on the size of the application, you may want to create more specific failure types for different system or external service scenarios.

---

### AggregateFailure

Represents a snapshot of multiple failures, typically produced during aggregation of multiple results.
``` csharp
new AggregateFailure(failures);
```
This type is used when combining multiple Result instances (e.g. via Aggregate), and more than one failure occurred.

#### Notes
- The contained failures are flattened and read-only
- This type is not used for composition, only as a final result
- No additional failures can be added after creation

---

## Design notes

1. Failures are atomic => Each `Failure` represents a single error. Even aggregate types represent a **single failure state**, not a composable structure.
1. Prefer specific types => Use specific failure types when possible. Use `DomainFailure` and `SystemFailure` only as a fallback.
1. Summary types are terminal => An `AggregateFailure` is read-only and non-composable.