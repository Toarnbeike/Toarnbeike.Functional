# Failure Types

A `Failure` represents an error state in a `Result` or `Result<TValue>`. It is a closed record with a `Message` and a set of built-in derived failure types.

For custom failure scenarios, it is recommended to create new `Failure` types that inherit from one of the existing base types, such as `DomainFailure` or `SystemFailure`. This allows for clear categorization and handling of different failure cases.

An `AggregateFailure` can contain multiple failures, including nested aggregates. Its `Failures` property retains the supplied enumerable; it does not create an immutable snapshot or flatten nested failures.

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
| [`ValidationFailure`](#validationfailure)  |	Property, ValidationMessage | Validation failure for the specified property |
| [`DomainFailure`](#domainfailure)          |	Message                 | Business logic failure                         |
| [`ExceptionFailure`](#exceptionfailure)    |	Exception               | Caught or unhandled exception                  |
| [`SystemFailure`](#systemfailure)          |	System, Message         | Failure on system or external system level     |
| [`AggregateFailure`](#aggregatefailure)    |	Failures                | Multiple failures from aggregation              |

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
new SystemFailure("Database", "Connection failed");
```
Use this type for:

- system errors
- external service failures

Depending on the size of the application, you may want to create more specific failure types for different system or external service scenarios.

---

### AggregateFailure

Represents multiple failures, typically produced during aggregation of multiple results.
``` csharp
new AggregateFailure(failures);
```
This type is used when combining multiple Result instances (e.g. via Aggregate), and more than one failure occurred.

#### Notes
- The supplied enumerable is retained and can contain nested `AggregateFailure` instances.
- Mutating an underlying collection can change the failures seen when it is enumerated. The aggregate's message is constructed at creation time and does not update with later changes.

---

## Design notes

1. Prefer specific types => Use specific failure types when possible. Use `DomainFailure` and `SystemFailure` only as a fallback.
1. Snapshot when needed => Materialize or copy failures before constructing an `AggregateFailure` if the source can change.
