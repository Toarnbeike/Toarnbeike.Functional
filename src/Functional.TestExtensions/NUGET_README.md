![CI](https://github.com/Toarnbeike/Toarnbeike.Functional/actions/workflows/build.yaml/badge.svg)
[![.NET 11](https://img.shields.io/badge/.NET-11.0-blueviolet.svg)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/Toarnbeike/Toarnbeike.Functional/blob/main/LICENSE)

# Toarnbeike.Functional.TestExtensions

This package provides **assertion helpers for tests** using Toarnbeike options and results. Install it in test projects; for regular application projects, use [Toarnbeike.Functional](https://www.nuget.org/packages/Toarnbeike.Functional) instead.

The `ShouldBe...` extensions intentionally throw `AssertionFailedException` when an assertion fails, allowing the test runner to report a failed test. They are test assertions, not a replacement for the normal exception-free handling of options and results in application code.

## Features

- **Option assertions:** `ShouldBeSome` returns the contained value; `ShouldBeNone` verifies that no value is present. Both accept an optional failure message.
- **Result assertions:** `ShouldBeSuccess` checks success and returns the value for `Result<T>`. `ShouldBeFailure` returns the failure for inspection.
- **Typed failure assertions:** `ShouldBeFailureOfType<TFailure>` verifies and returns a failure of the requested type.
- **Test failures:** `TestFailure` provides a failure for test scenarios; `ShouldBeTestFailure` verifies and returns it.

The package targets .NET 11 and references `Toarnbeike.Functional`. It does not depend on a particular test framework.

## Quick start

Reference `Toarnbeike.Functional.TestExtensions` in your test project and import its namespace:

```csharp
using Toarnbeike.Functional.TestExtensions;
using Toarnbeike.Options;
using Toarnbeike.Results;

Option<string> name = "Ada";
string value = name.ShouldBeSome(); // "Ada"

Option<string> missing = Option.None;
missing.ShouldBeNone();

Result<int> success = 42;
int number = success.ShouldBeSuccess(); // 42

Result<int> failed = new DomainFailure("Invalid input");
DomainFailure failure = failed.ShouldBeFailureOfType<DomainFailure>();

Result<int> testResult = new TestFailure("example");
TestFailure testFailure = testResult.ShouldBeTestFailure();
```

Use the returned values and failures in further assertions appropriate to your test framework. `ShouldBeSuccess`, `ShouldBeFailure`, and `ShouldBeTestFailure` also support non-generic `Result`; `ShouldBeTestFailure` can be called directly on a `Failure`.

See the [test extensions guide](https://github.com/Toarnbeike/Toarnbeike.Functional/blob/main/docs/Functional.TestExtensions.md) for the full assertion reference and examples.

For application code and more information on these types, see the [Functional package](https://www.nuget.org/packages/Toarnbeike.Functional) and the [Options](https://github.com/Toarnbeike/Toarnbeike.Functional/blob/main/docs/Options.md) and [Results](https://github.com/Toarnbeike/Toarnbeike.Functional/blob/main/docs/Results.md) guides.