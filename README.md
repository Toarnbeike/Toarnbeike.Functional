![CI](https://github.com/Toarnbeike/Toarnbeike.Functional/actions/workflows/build.yaml/badge.svg)
[![.NET 11](https://img.shields.io/badge/.NET-11.0-blueviolet.svg)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/Toarnbeike/Toarnbeike.Functional/blob/main/LICENSE)

# Toarnbeike.Functional

This package brings together **functional-style options, results, and validation rules** for .NET. It references the Options, Results, and Rules packages, adds global usings for their core and extension namespaces, and provides conversions between options and results.

## Packages

- [Toarnbeike.Functional.Options](https://www.nuget.org/packages/Toarnbeike.Functional.Options) represents a value that may be absent with `Option<T>`.
- [Toarnbeike.Functional.Results](https://www.nuget.org/packages/Toarnbeike.Functional.Results) represents success or failure with `Result` and `Result<T>`.
- [Toarnbeike.Functional.Rules](https://www.nuget.org/packages/Toarnbeike.Functional.Rules) provides validation rules and reusable validators.

Install `Toarnbeike.Functional` to use them together, or reference the individual packages when you only need a subset. This package targets .NET 11.

## Features

- **Automatic global usings:** The package's build properties import the Options, Results, and Rules namespaces, including their collection and extension namespaces where available.
- **Option-to-result conversion:** `AsResult` turns a present value into a success and uses a failure factory when the option is `None`.
- **Result-to-option conversion:** `AsOption` keeps a successful value or converts a failure to `None`.
- **Async conversions:** `AsResultAsync` and `AsOptionAsync` convert tasks containing options and results.
- **Integrated validation:** Rules can validate option values and return results with failure details.

## Quick start

The conversion extensions live in separate namespaces, which must be imported explicitly:

```csharp
using System;
using Toarnbeike.Functional.Options.Extensions;
using Toarnbeike.Functional.Results.Extensions;

Option<string> name = "Ada";

// Validate the optional value; a missing value is a failure.
Result<Option<string>> validation = Rule.ForSome(name, "Name").NotWhitespace();

// Convert a missing option to a result with an explicit failure.
Option<string> missing = Option.None;
Result<string> result = missing.AsResult(() => new DomainFailure("Name is missing"));

// Convert a result back to an option.
Option<string> optional = result.AsOption(); // None
Console.WriteLine(optional.Reduce("No name")); // No name
```

`AsResult` calls its failure factory only for `None`. `AsOption` is a lossy conversion: failure details are discarded. The async counterparts accept `Task<Option<T>>` and `Task<Result<T>>`, respectively.

See the [conversion guide](https://github.com/Toarnbeike/Toarnbeike.Functional/blob/main/docs/Functional.Extensions.md) for details on the synchronous conversions.

For detailed guides, see [Options](https://github.com/Toarnbeike/Toarnbeike.Functional/blob/main/docs/Options.md), [Results](https://github.com/Toarnbeike/Toarnbeike.Functional/blob/main/docs/Results.md), and [Rules](https://github.com/Toarnbeike/Toarnbeike.Functional/blob/main/docs/Rules.md).
