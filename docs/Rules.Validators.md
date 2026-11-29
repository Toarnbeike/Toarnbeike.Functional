# Toarnbeike.Rules validators

`IValidator<T>` defines a reusable `Validate` operation returning `Result<T>`. The abstract `Validator<T>` base class implements it by evaluating registered rules and translating their failures into validation failures.

---

## Creating a validator

Inherit from `Validator<T>` and override `RegisterRules`. Add functions that accept the object and return an `IResult`, such as the results of rule extensions.

```csharp
using Toarnbeike.Results;
using Toarnbeike.Rules;
using Toarnbeike.Rules.Extensions;

IValidator<Customer> validator = new CustomerValidator();
Result<Customer> result = validator.Validate(new Customer("", 17));

if (result.TryGetFailure(out var failure))
{
	if (failure is ValidationFailureSummary summary)
	{
		foreach (var message in summary.GetFailuresFor("Name"))
			Console.WriteLine(message);
	}
	else if (failure is ValidationFailure validation)
	{
		Console.WriteLine($"{validation.Property}: {validation.ValidationMessage}");
	}
	else
	{
		Console.WriteLine(failure.Message);
	}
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

Rules are registered lazily once per validator instance, on the first non-null validation. Each validation evaluates all registered rules in order; when they all succeed, the result contains the original object. An exception thrown by a rule propagates rather than becoming a validation failure.

---

## Validation failures

`Validator<T>` converts `RuleFailure`, `ValidationFailure`, `ValidationFailureSummary`, and recursively convertible `AggregateFailure` instances into validation failures. One converted failure is returned as a `ValidationFailure`; multiple failures produce a `ValidationFailureSummary`, grouped by property name. Indexed item failures use names such as `Names[1]`.

Use `summary.Failures` for all grouped messages or `summary.GetFailuresFor(propertyName)` for one property. The latter returns an empty sequence when no messages exist. Check for `ValidationFailureSummary` before `ValidationFailure`, since the summary derives from it.

If a registered rule returns a failure that cannot be converted, the validator returns the first such failure instead of a summary. For a null input, the base validator skips registration and evaluation and returns an `ExceptionFailure` from `Result.Success`; do not rely on it for a property-level required-value message. Custom `IValidator<T>` implementations may have different behavior.

---

## Related documentation

- [Rule targets](Rules.md) explains how to select values, collections, and options.
- [Rule extensions](Rules.Extensions.md) lists the available validation checks.
- [Results and failures](Results.md) explains result handling.