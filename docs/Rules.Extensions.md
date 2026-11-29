# Toarnbeike.Rules.Extensions

This namespace provides **extension methods for applying validation rules** to `RuleTarget<TProperty, TEvaluation>` values created by `Rule`.
Each extension evaluates the target and returns a `Result<TProperty>`: the original property on success, or a failure describing the failed rule.

```csharp
using Toarnbeike.Rules;
using Toarnbeike.Rules.Extensions;
```

---

## Overview

| Target | Methods | Description |
|--------|---------|-------------|
| [String](#string-rules) | `NotEmpty`, `NotWhitespace`, `MinLength`, `MaxLength`, `LengthBetween`, `MatchesRegex` | Check text and its length or format |
| [Number](#numeric-rules) | `GreaterThan`, `AtLeast`, `AtMost`, `LessThan`, `Between`, `EqualTo`, `NotEqualTo`, `MultipleOf` | Compare numbers, optionally with tolerance |
| [Collection](#collection-rules) | `NotEmpty`, `HasAtLeast`, `HasAtMost`, `HasBetween`, `Contains`, `NotContains` | Check an enumerable's size or contents |
| [Date and time](#date-and-time-rules) | `OnOrBefore`, `OnOrAfter`, `Between` | Compare dates and date-times |
| [TimeSpan](#timespan-rules) | `AtLeast`, `AtMost`, `Between`, `Around` | Compare durations |
| [Enum](#enum-rules) | `IsDefined`, `OneOf`, `NotOneOf` | Check defined, allowed, or excluded enum values |
| [Guid](#guid-rules) | `NotEmpty`, `Version` | Check a GUID's value or version |
| [Object](#object-rules) | `Equal`, `NotEqual`, `Must`, `MustNot` | Compare reference types or apply a predicate |

All methods accept an optional custom `message`, except `Must` and `MustNot`, which require one. The tables below omit this common parameter.

---

## String rules

These methods apply to targets evaluating `string` values.

| Method | Validation |
|--------|------------|
| `NotEmpty()` | The string is not null or empty. |
| `NotWhitespace()` | The string is not null, empty, or whitespace-only. |
| `MinLength(minLength)` | Its length is at least `minLength`. |
| `MaxLength(maxLength)` | Its length is at most `maxLength`. |
| `LengthBetween(minLength, maxLength)` | Its length is within the inclusive bounds. |
| `MatchesRegex(pattern)` | The string matches the regular expression. |

```csharp
var name = "Ada";
var nameResult = Rule.For(name).LengthBetween(2, 50);
var formatResult = Rule.For(name).MatchesRegex("^[A-Za-z]+$", "Use letters only");
```

`MatchesRegex` uses `RegexOptions.None` and a one-second timeout. Invalid patterns and regex timeouts can throw exceptions. Length and regex rules access the string directly, so use non-null values for those rules.

---

## Numeric rules

These methods apply to numeric types implementing `INumber<T>` and `IMinMaxValue<T>`, such as `int`, `double`, and `decimal`.

| Method | Validation |
|--------|------------|
| `GreaterThan(min)` | The value is strictly greater than `min`. |
| `AtLeast(min)` | The value is greater than or equal to `min`. |
| `AtLeast(min, tolerance)` | The value is at least `min - tolerance`. |
| `AtMost(max)` | The value is less than or equal to `max`. |
| `AtMost(max, tolerance)` | The value is at most `max + tolerance`. |
| `LessThan(max)` | The value is strictly less than `max`. |
| `Between(min, max)` | The value is within the inclusive bounds. |
| `Between(min, max, tolerance)` | The value is between `min - tolerance` and `max + tolerance`, inclusive. |
| `EqualTo(comparison, tolerance)` | The value is within the inclusive tolerance around `comparison`. |
| `NotEqualTo(comparison, tolerance)` | The value is strictly outside the tolerance around `comparison`. |
| `MultipleOf(factor)` | The remainder after division by `factor` is zero. |
| `MultipleOf(factor, tolerance)` | The remainder is at most `tolerance` or at least `factor - tolerance`. |

```csharp
var ageResult = Rule.For(20, "Age").AtLeast(18);
var measurementResult = Rule.For(10.1, "Measurement").EqualTo(10.0, 0.2);
var quantityResult = Rule.For(12, "Quantity").MultipleOf(3);
```

Numeric tolerances must be non-negative, and `MultipleOf` requires a nonzero factor; invalid arguments throw `ArgumentOutOfRangeException`. For tolerance-based bounds, arithmetic is capped at the numeric type's minimum and maximum. The tolerance overload of `MultipleOf` compares the signed remainder as shown above; it does not normalize negative values or factors.

---

## Collection rules

These methods apply to targets evaluating an `IEnumerable<TItem>` as a whole. Count bounds are inclusive; containment uses the default equality comparer.

| Method | Validation |
|--------|------------|
| `NotEmpty()` | The collection contains at least one item. |
| `HasAtLeast(minCount)` | It contains at least `minCount` items. |
| `HasAtMost(maxCount)` | It contains at most `maxCount` items. |
| `HasBetween(minCount, maxCount)` | Its count is within the inclusive bounds. |
| `Contains(expected)` | It contains `expected`. |
| `NotContains(unexpected)` | It does not contain `unexpected`. |

```csharp
IEnumerable<string> tags = new[] { "dotnet", "validation" };
var countResult = Rule.For(tags).HasAtLeast(1);
var containsResult = Rule.For(tags).Contains("dotnet");
var itemResult = Rule.ForEach(tags).NotWhitespace();
```

Use `Rule.For` with an `IEnumerable<TItem>`-typed value to validate the collection itself; `Rule.ForEach` instead applies a rule to each item. Collection rules enumerate the sequence, and `HasBetween` may enumerate it twice.

---

## Date and time rules

The same methods are available separately for `DateOnly`, `DateTime`, and `DateTimeOffset`. Each argument must be of the corresponding type.

| Method | Validation |
|--------|------------|
| `OnOrBefore(date)` | The value is less than or equal to `date`. |
| `OnOrAfter(date)` | The value is greater than or equal to `date`. |
| `Between(startDate, endDate)` | The value is within the inclusive bounds. |

```csharp
var date = new DateOnly(2026, 6, 1);
var dateResult = Rule.For(date).OnOrAfter(new DateOnly(2026, 1, 1));
var time = new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero);
var timeResult = Rule.For(time).OnOrBefore(new DateTimeOffset(2026, 12, 31, 0, 0, 0, TimeSpan.Zero));
```

---

## TimeSpan rules

| Method | Validation |
|--------|------------|
| `AtLeast(min)` | The duration is greater than or equal to `min`. |
| `AtMost(max)` | The duration is less than or equal to `max`. |
| `Between(min, max)` | The duration is within the inclusive bounds. |
| `Around(expected, tolerance)` | The duration is between `expected - tolerance` and `expected + tolerance`, inclusive. |

```csharp
var duration = TimeSpan.FromMinutes(5);
var durationResult = Rule.For(duration).Between(TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(10));
var approximateResult = Rule.For(duration).Around(TimeSpan.FromMinutes(5), TimeSpan.FromSeconds(30));
```

`Around` performs ordinary `TimeSpan` arithmetic; it does not validate the tolerance or guard against arithmetic overflow.

---

## Enum rules

These methods apply to enum values. The `OneOf` and `NotOneOf` arguments are arrays of the same enum type.

| Method | Validation |
|--------|------------|
| `IsDefined()` | The value is defined by the enum, using `Enum.IsDefined`. |
| `OneOf(validValues)` | The value is in the array of allowed values. |
| `NotOneOf(invalidValues)` | The value is not in the array of disallowed values. |

```csharp
var day = DayOfWeek.Monday;
var definedResult = Rule.For(day).IsDefined();
var weekdayResult = Rule.For(day).NotOneOf(new[] { DayOfWeek.Saturday, DayOfWeek.Sunday });
```

For flags enums, `IsDefined` requires an explicitly defined value; a combination of defined flags is not necessarily defined.

---

## Guid rules

| Method | Validation |
|--------|------------|
| `NotEmpty()` | The GUID is not `Guid.Empty`. |
| `Version(version)` | The GUID's `Version` property equals `version`. |

```csharp
var id = Guid.NewGuid();
var idResult = Rule.For(id).NotEmpty();
var versionResult = Rule.For(id).Version(4);
```

---

## Object rules

These methods apply to reference-type targets (`TObject : class`). Equality uses `EqualityComparer<TObject>.Default`.

| Method | Validation |
|--------|------------|
| `Equal(other)` | The value equals `other`. |
| `NotEqual(other)` | The value does not equal `other`. |
| `Must(predicate, message)` | The predicate returns `true`. |
| `MustNot(predicate, message)` | The predicate returns `false`. |

```csharp
var name = "Ada";
var equalityResult = Rule.For(name).NotEqual("Guest");
var predicateResult = Rule.For(name).Must(value => value.StartsWith("A"), "Name must start with A");
```

---

## Notes

- Rule extensions evaluate immediately and return results, not another rule target. Register separate rules when checking multiple conditions.
- `Rule.For` evaluates a value or selector, `Rule.If` conditionally includes a value, `Rule.ForEach` evaluates each item, and `Rule.ForSome` / `Rule.IfSome` handle Options. An empty evaluation succeeds unless the target specifies a failure, as `ForSome` does for `None`.
- For an individual failed evaluation, the result contains a `RuleFailure`. Multiple evaluated items can produce indexed failures, combined in an `AggregateFailure` if more than one item fails. A `Validator<T>` translates rule failures into `ValidationFailure` or `ValidationFailureSummary`.
- Rule failure messages can be customized with `message`. Invalid arguments, selector or predicate exceptions, and other runtime errors are not converted into validation failures.