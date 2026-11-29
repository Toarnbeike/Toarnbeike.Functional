# Toarnbeike.Rules

The Rules package provides functional-style validation built on [Results](Results.md).
The `Rule` factory creates a target describing what to validate; a rule extension evaluates that target and returns a result.

---

## Contents

1. [Quick start](#quick-start)
1. [Rule targets and results](#rule-targets-and-results)
1. [For](#for)
1. [If](#if)
1. [ForEach](#foreach)
1. [ForSome](#forsome)
1. [IfSome](#ifsome)
1. [Extensions](#extensions)
1. [Validators](#validators)

---

## Quick start

```csharp
using Toarnbeike.Results;
using Toarnbeike.Rules;
using Toarnbeike.Rules.Extensions;

var name = "Ada";
Result<string> result = Rule.For(name, "Name").NotWhitespace();

if (result.TryGetValue(out var validName))
{
	Console.WriteLine(validName);
}
else if (result.TryGetFailure(out var failure))
{
	Console.WriteLine(failure.Message);
}
```

---

## Rule targets and results

Each factory returns a `RuleTarget<TProperty, TEvaluation>`. `TProperty` is the type of the original selected property, while `TEvaluation` is the type checked by the extension. Applying an extension returns a `Result<TProperty>`: success contains the original selected property, not necessarily the individual value checked.

All five factories have overloads accepting either a value or a selector, and an optional `propertyName` used in failures. When omitted, the name is inferred from the caller expression: for example, `Rule.For(customer.Name)` uses `Name`. Inference is based on the expression text; provide an explicit name for complex expressions or when a stable name is important.

Creating a target does not run its validation. Each extension invocation obtains the selected property and evaluates the rule. A value argument is evaluated when the factory is called; a selector is invoked when the extension runs. Selectors can therefore observe later changes and are invoked again if the target is reused.

A failed single evaluation produces a `RuleFailure`, with a property name, failure message, and optional item index. Most extensions accept an optional custom failure message. Extensions return results immediately, so apply separate rules to check multiple conditions.

---

## For

`Rule.For` creates a target that evaluates a single value. Supply either the value or a parameterless selector.

```csharp
var age = 20;
Result<int> adult = Rule.For(age, "Age").AtLeast(18);
Result<int> selected = Rule.For(() => age, "Age").AtMost(120);
```

Use `For` to validate a collection itself with collection extensions; use `ForEach` to validate its elements.

---

## If

`Rule.If` includes a value in the evaluation only if its `Func<bool>` condition returns true. When false, the extension does not evaluate the value and returns success with the selected property.

```csharp
var requiresCode = false;
var code = "";
Result<string> result = Rule.If(() => requiresCode, code, "Code").NotEmpty(); // Success
```

The condition is checked when the extension runs. The value is selected **before** the condition is checked, even when using a selector and the condition is false; do not rely on `If` to prevent selector side effects or exceptions.

---

## ForEach

`Rule.ForEach` applies an extension to each element of a sequence, accepting either an `IEnumerable<T>` or a selector returning one. The result contains the original sequence when all evaluations pass; an empty sequence succeeds.

```csharp
using System.Collections.Generic;

IEnumerable<string> names = new[] { "Ada", "", "Grace", "" };
Result<IEnumerable<string>> result = Rule.ForEach(names, "Names").NotWhitespace();
```

Every item is evaluated. If the sequence has exactly one item and it fails, the `RuleFailure` has no index. If the sequence has multiple items, each failure has its zero-based index; one failure is returned directly, while multiple failures are combined in an `AggregateFailure`.

---

## ForSome

`Rule.ForSome` requires an `Option<T>` to contain a value, then applies the extension to that value. A `None` produces a `RuleFailure` with the message `Expected Some value, received None`, without invoking the extension's evaluation. A custom message passed to the extension applies to its own failed evaluation, not the missing-option failure.

```csharp
using Toarnbeike.Options;

Option<string> name = Option.Some("Ada");
Result<Option<string>> result = Rule.ForSome(name, "Name").NotWhitespace();

Option<string> missing = Option.None;
Result<Option<string>> missingResult = Rule.ForSome(missing, "Name").NotWhitespace(); // Failure
```

On success the result contains the original option, not its unwrapped value. A selector returning an option is also supported.

---

## IfSome

`Rule.IfSome` applies the extension when an `Option<T>` contains a value, and skips it when the option is `None`. Unlike `ForSome`, a missing value succeeds.

```csharp
Option<string> nickname = Option.None;
Result<Option<string>> result = Rule.IfSome(nickname, "Nickname").NotWhitespace(); // Success with None
```

As with `ForSome`, the success value is the original option, and an option selector is also supported.

---

## Extensions

The `Toarnbeike.Rules.Extensions` namespace supplies rules for strings, numbers, collections, dates and times, enums, GUIDs, and reference types. See the [extension reference](Rules.Extensions.md) for all methods, parameters, and examples.

## Validators

Use `IValidator<T>` and the `Validator<T>` base class to group rules into reusable object validators. See the [validator guide](Rules.Validators.md) for registration, execution, and failure handling.