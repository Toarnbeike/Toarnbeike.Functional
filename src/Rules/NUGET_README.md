![CI](https://github.com/Toarnbeike/Toarnbeike.Functional/actions/workflows/build.yaml/badge.svg)
[![.NET 11](https://img.shields.io/badge/.NET-11.0-blueviolet.svg)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/Toarnbeike/Toarnbeike.Functional/blob/main/LICENSE)

# Toarnbeike.Rules

This package provides **functional-style validation and guard rules** for .NET, built on Toarnbeike.Results.
Apply a rule to a value to receive a result, or group rules in a reusable validator that returns the original value on success and validation failures on failure.

## Features

- **Explicit validation results:** Handle failed rules as results rather than using exceptions for validation control flow.
- **Built-in rules:** Validate strings, numbers, dates and times, collections, enums, GUIDs, and objects.
- **Reusable validators:** Register rules for an object and collect failures across its properties.
- **Collection and conditional rules:** Validate each item in a sequence or apply a rule only when a condition is met.
- **Option support:** Require an option to contain a value with `ForSome`, or validate it only when present with `IfSome`.
- **Useful failure details:** Infer property names from expressions, override names and messages, and inspect property-level validation failures.

## Quick start

Install the `Toarnbeike.Functional` package. It targets .NET 11 and references the Options and Results packages.

```csharp
using System;
using Toarnbeike.Results;
using Toarnbeike.Rules;
using Toarnbeike.Rules.Extensions;

// Apply a single rule. A failure is a RuleFailure; success contains the value.
Result<int> ageResult = Rule.For(17, "Age").AtLeast(18);

// Register rules once in a reusable validator.
var customer = new Customer("", 17);
Result<Customer> result = new CustomerValidator().Validate(customer);

switch (result)
{
	case Customer validCustomer:
		Console.WriteLine($"Valid customer: {validCustomer.Name}");
		break;
	case Failure failure:
		if (failure is ValidationFailureSummary summary)
		{
			foreach (var message in summary.GetFailuresFor("Name"))
				Console.WriteLine(message); // Name cannot be null or whitespace
		}
		else if (failure is ValidationFailure validationFailure)
		{
			Console.WriteLine($"{validationFailure.Property}: {validationFailure.ValidationMessage}");
		}
		break;
}

public sealed record Customer(string Name, int Age);

public sealed class CustomerValidator : Validator<Customer>
{
	protected override void RegisterRules(RuleCollection<Customer> rules)
	{
		rules.Add(customer => Rule.For(customer.Name).NotWhitespace());
		rules.Add(customer => Rule.For(customer.Age).AtLeast(18, "Must be at least 18"));
	}
}
```

Key properties of working with Rules:
- `Rule.For` accepts a value or a selector and infers the property name unless one is supplied explicitly. Each rule returns a `Result<T>`.
- `Rule.ForEach` applies a rule to each item; failures from multiple evaluated items include their indexes. `Rule.If` applies a rule only when its condition is true.
- A validator returns a `ValidationFailure` for one validation failure or a `ValidationFailureSummary` for multiple failures. The summary groups messages by property name.
- `Validator<T>.Validate` returns an `ExceptionFailure` for a null input, without evaluating registered rules.

See the [Rules guide](https://github.com/Toarnbeike/Toarnbeike.Functional/blob/main/docs/Rules.md) for details and examples.
