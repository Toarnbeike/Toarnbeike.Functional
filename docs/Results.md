![CI](https://github.com/Toarnbeike/Toarnbeike.Functional/actions/workflows/build.yaml/badge.svg)
[![.NET 11.0](https://img.shields.io/badge/.NET-11.0-blueviolet.svg)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

# Toarnbeike.Results

This package provides a **lightweight, functional-style result abstraction** for explicit error handling in .NET, building on C# union types.

Modelled as a `union Result<TValue>(TValue, Failure)`, a Result represents the outcome of an operation that can either succeed or fail, without relying on exceptions.
For success, it can contain a value of type `TValue`, while for failure, it contains a `Failure` record with error details.

In situations where no value is needed, a `Result` can be used to represent success or failure without an associated value.

Using results enhances code clarity and reliability by enabling clear, exception-free handling of success, failure, and validation outcomes.

## Features

- **Explicit error handling:** Avoid exceptions for control flow; return meaningful failures instead.
- **Fluent extension methods:** Compose operations with `Bind`, `Map`, `Tap`, `BindTap`, and more.
- **Fluent collection extensions:** Handle collections of results with `Aggregate`, `Sequence`, `Split` and more.
- **Rich validation support:** Aggregate validation failures with rich property-level details.
- **Seamless async support:** Works naturally with Task and async pipelines.
- **Functional programming inspired:** Inspired by FP principles for predictable, readable, and maintainable error handling.

---

## Contents
1. [Quick start](#quick-start)
1. [Core concepts](#core-concepts)
1. [Extensions](#extensions)
1. [Collections](#collections)
1. [LINQ Query syntax support](#linq-query-syntax-support)
1. [Result.Try support](#resulttry-support)
1. [Inspiration](#inspiration)
1. [Conclusion](#conclusion)

---

## Quick start

This example demonstrates the most common workflow when using results:
construction, transformation and consumption.

```csharp
using Toarnbeike.Results;			// Base namespace for Result, Result<TValue> and Failure
using Toarnbeike.Results.Extensions;		// For functional extensions on Result and Result<TValue>
```

A result can represent either success (with or without a value) or failure (with error details):

```csharp
// Success Results
Result<int> result = 42; 
Result<int> failureResult = new DomainFailure("Something went wrong");

// Transform a result
var mapped = result.Map(val => $"success: {val}");         // Mapped to Result<string>
var bound = failureResult.Bind(val => Result.Success(val * 2)); // Remains a failure.

// Consume the result
var matched = mapped switch 
{
    string value => value,
    Failure failure => $"failure: {failure.Message}"
};

Console.WriteLine(matched); // Output: success: 42
```

---

## Core concepts

### What is a `Result`?

A result represents one of two possible states, either a **success** or a **failure**.
At any point, the result is either in a success state or in a failure state.

### What is a `Failure`?

A failure is a state of a `Result`, represented by a `Failure` record with a human-readable `Message`.
Built-in failure types include `ValidationFailure`, `DomainFailure`, `ExceptionFailure`, `SystemFailure`, and `AggregateFailure`.
It is encouraged to create specific failure types that inherit one of these base types, for e.g. business related failures, create a new failure type that inherits from `DomainFailure`.
For the more details regarding failures and the already provided failure types, see [Failures](Results.Failures.md)

### What is a `Result<TValue>`?

A `Result<TValue>` is a result which carries a payload, the TValue, if the result is a success.

### Construction

Results can be constructed either by using the static factory methods, or using implicit conversion from a value or a failure.

```csharp
var a = Result.Success();               // Result, state: success
var b = Result.Failure(failure);        // Result, state: failure
var c = Result.Success(42);             // Result<int>, state: success, value: 42
var d = Result.Failure<int>(failure);   // Result<int>, state: failure

Result e = failure;                     // Result, state: failure
Result<int> f = 42;                     // Result<int>, state: success, value: 42
Result<int> g = failure;                // Result<int>, state: failure
```

### Transformations

Results can be transformed on value using the many provided extension methods.
For an overview of the available methods, see [Extensions](#extensions).
For a detailed description of each of the methods, see [Extension documentation](Results.Extensions.md).

### Consumption

Results can be consumed either by
- using a switch expression on the union, handling both the success and failure states.
- using the TryGet methods, either to get the value if a success or the failure if a failure.

```csharp
Result<int> result = 42;
var output = result switch
{
    int value => $"success: {value}",
    Failure failure => failure.Message
};

Console.WriteLine(output); // Output: success: 42

if (result.TryGetFailure(out var failure))
{
    // do something with the failure.
}
```

---

## Extensions

The `Toarnbeike.Results.Extensions` namespace includes rich extensions for `Result` and `Result<TValue>`:

| Method                | `Result`  | `Result<T>` | Description                                      |
|-----------------------|-----------|-------------|--------------------------------------------------|
| `Bind(...)`           | [x]       | [x]         | Chains operations returning `Result<TOut>`       |
| `Map(...)`            | [x]       | [x]         | Transforms the success value                     |
| `Tap(...)`            | [x]       | [x]         | Executes side-effects on success                 |
| `TapFailure(...)`     | [x]       | [x]         | Executes side-effects on failure                 |
| `BindTap(...)`        | [x]       | [x]         | Chains a result operation without changing value |
| `Combine(...)`        | [ ]       | [x]         | Combines two results into a new value            |
| `CombineBind(...)`    | [ ]       | [x]         | Combines two results into a new result           |
| `TryGetValue(...)`    | [ ]       | [x]         | Gets the success value if available              |
| `TryGetFailure(...)`  | [x]       | [x]         | Gets the failure if present                      |

Composition methods support task-based overloads. Await a task before calling `TryGetValue` or `TryGetFailure` on its result.

For information per method see the [Extensions docs](Results.Extensions.md).

---

## Collections

The `Toarnbeike.Results.Collections` namespace provides extension methods for working with collections of results:

| Method              | `Result`  | `Result<T>` | Description                                 |
|---------------------|-----------|-------------|---------------------------------------------|
| `Aggregate(...)`    | [x]       | [x]         | Collects all values or all failures if any  |
| `Sequence(...)`     | [ ]       | [x]         | Collects successes or returns first failure |
| `AllSuccess(...)`   | [x]       | [x]         | Checks if all results are successful        |
| `Failures(...)`     | [x]       | [x]         | Extracts all failures                       |
| `SuccessValues(...)`| [ ]       | [x]         | Extracts all success values                 |
| `Split(...)`        | [ ]       | [x]         | Splits results into successes and failures  |

All methods support `async` variants and operate seamlessly with `IEnumerable<Task<Result<TValue>>>`.

For information per method see the [Collections docs](Results.Collections.md).

---

## LINQ Query syntax support

Toarnbeike.Results supports C# LINQ query syntax for composing `Result<TValue>` pipelines using `from`, `select`, `let`, and `where`.

This provides an alternative, declarative way to compose `Bind`, `Map`, and `BindTap` operations while preserving the same failure propagation semantics.

Failures are automatically propagated and short-circuit execution of the query.

See the [LINQ extensions docs](Results.Linq.md) for details and examples.

---

## Result.Try support

By using the `Result.Try` static method, you can safely execute an action or a function that may throw an exception.
If an exception is thrown during execution, it is caught and wrapped in an `ExceptionFailure`, which is returned as a failure result.
On the other hand, if the execution is successful, a `Result` or `Result<TValue>` is returned with the result of the execution.

```csharp
var result = Result.Try(() => SomeOperationThatMayThrow());
```

Choose the method based on the delegate's return type:

| Method | Delegate | Return type |
|--------|----------|-------------|
| `Result.Try` | `Action` or `Func<T>` | `Result` or `Result<T>` |
| `Result.TryAsync` | `Func<Task>` or `Func<Task<T>>` | `Task<Result>` or `Task<Result<T>>` |
| `Result.TryValueAsync` | `Func<ValueTask>` or `Func<ValueTask<T>>` | `Task<Result>` or `Task<Result<T>>` |

For asynchronous operations, pass a delegate and await the result:

```csharp
Result<int> taskResult = await Result.TryAsync(() => Task.FromResult(42));
Result<int> valueTaskResult = await Result.TryValueAsync(() => ValueTask.FromResult(42));
```

Each method executes the delegate and captures exceptions as `ExceptionFailure`. The async methods also capture exceptions raised while awaiting the operation. For a `Task<T>` or `ValueTask<T>` operation that returns null, the async generic overloads return an `ExceptionFailure` rather than a successful null value.

---

## Inspiration

This project draws inspiration from:
- [Zoran Horvat (youtube)](https://www.youtube.com/@zoran-horvat)
- [Ardalis.Result (github)](https://www.nuget.org/packages/Ardalis.Result)
- [CSharpFunctionalExtensions (github)](https://www.nuget.org/packages/CSharpFunctionalExtensions)
 
---

## Conclusion

> Exceptions should be exceptional.
> Results give you clarity, safety, and composability without relying on exceptions for control flow.