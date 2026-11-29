# Toarnbeike.Functional.TestExtensions

This package provides assertion helpers for `Option<T>` and `Result` types. Install it in **test projects**; use [Toarnbeike.Functional](https://www.nuget.org/packages/Toarnbeike.Functional) for regular application projects.

The `ShouldBe...` methods intentionally throw `AssertionFailedException` when expectations are not met so a test runner can report the failure. They are not intended for application control flow, where Options and Results make absence and failure explicit without relying on assertion exceptions.

```csharp
using Toarnbeike.Functional.TestExtensions;
using Toarnbeike.Options;
using Toarnbeike.Results;
```

---

## Overview

| Method | Target | On success |
|--------|--------|------------|
| `ShouldBeSome(message)` | `Option<T>` | Returns the contained value. |
| `ShouldBeNone(message)` | `Option<T>` | Returns without a value. |
| `ShouldBeSuccess()` | `Result` or `Result<T>` | Returns nothing for `Result`, or the value for `Result<T>`. |
| `ShouldBeFailure()` | `Result` or `Result<T>` | Returns the failure. |
| `ShouldBeFailureOfType<TFailure>()` | `IResult` | Returns the failure as `TFailure`. |
| `ShouldBeTestFailure()` | `Result`, `Result<T>`, or `Failure` | Returns the `TestFailure`. |

The option assertion messages are optional. Result assertions do not take custom messages. Returned values and failures can be checked further with your test framework's assertions.

---

## Option assertions

`ShouldBeSome` verifies that the option contains a value and returns it. `ShouldBeNone` verifies that the option has no value. Both throw `AssertionFailedException` for the opposite state, using the optional message when supplied.

```csharp
Option<string> name = "Ada";
string value = name.ShouldBeSome("Expected a name");

Option<string> missing = Option.None;
missing.ShouldBeNone();
```

---

## Result assertions

`ShouldBeSuccess` verifies success; for `Result<T>`, it returns the success value. `ShouldBeFailure` verifies failure and returns it. Both work with generic and non-generic results and throw when the result is in the opposite state.

```csharp
Result<int> success = 42;
int value = success.ShouldBeSuccess();

Result failureResult = new DomainFailure("Invalid input");
Failure failure = failureResult.ShouldBeFailure();
```

`ShouldBeFailureOfType<TFailure>` works with `IResult`, including `Result` and `Result<T>`. It accepts a failure of the requested type or a derived type, and throws if the result succeeds or the failure has a different type.

```csharp
Result<int> result = new DomainFailure("Invalid input");
DomainFailure failure = result.ShouldBeFailureOfType<DomainFailure>();
```

---

## TestFailure

`TestFailure` is a `DomainFailure` intended for testing failure paths. Construct it with an identifier, or use `TestFailure.Instance`, which creates a failure with the identifier `"TestFailure"`.

`ShouldBeTestFailure` verifies a generic or non-generic result contains a `TestFailure`, or verifies a `Failure` directly. It returns the `TestFailure` for further inspection and throws for success or a different failure type.

```csharp
Result<int> result = new TestFailure("example");
TestFailure failure = result.ShouldBeTestFailure();
string identifier = failure.Identifier; // example

Result resultWithDefaultFailure = TestFailure.Instance;
TestFailure defaultFailure = resultWithDefaultFailure.ShouldBeTestFailure();
```