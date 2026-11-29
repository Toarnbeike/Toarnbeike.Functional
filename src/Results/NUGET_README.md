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

Key properties of working with Results:
- Return `Result<TValue>` for operations that can succeed or fail, and `Result` for operations that only indicate success or failure.
- Don't throw exceptions for control flow; instead, return a `Result` or `Result<TValue>` to indicate success or failure.
- Mapping, binding, etc. modifies the value when present, but failures remain `Result.Failure`.
- Switch expressions can be used to consume results, providing a clear and explicit way to handle both success and failure cases.

For a full developer guide, see the [documentation](https://github.com/Toarnbeike/Toarnbeike.Functional/blob/main/docs/Results.md).
