# Toarnbeike.Functional conversions

The `Toarnbeike.Functional` package provides extensions for converting between `Option<T>` and `Result<T>`. These are distinct from the nullable-value conversions in [Options.Extensions](Options.Extensions.md).

---

## AsResult

`AsResult` converts an `Option<T>` to a `Result<T>`. A present value becomes a success; for `None`, the supplied factory creates the failure. The factory is called only when the option is `None`.

```csharp
using Toarnbeike.Functional.Options.Extensions;
using Toarnbeike.Options;
using Toarnbeike.Results;

Option<string> name = "Ada";
Result<string> found = name.AsResult(() => new DomainFailure("Name is missing"));

Option<string> missing = Option.None;
Result<string> notFound = missing.AsResult(() => new DomainFailure("Name is missing"));
```

---

## AsOption

`AsOption` converts a `Result<T>` to an `Option<T>`. Success becomes a present value; any failure becomes `None`. This conversion is lossy: the failure and its details are discarded.

```csharp
using Toarnbeike.Functional.Results.Extensions;
using Toarnbeike.Options;
using Toarnbeike.Results;

Result<int> success = 42;
Option<int> present = success.AsOption();

Result<int> failure = new DomainFailure("Unavailable");
Option<int> missing = failure.AsOption(); // None
```

Use the original result when the failure's details are needed.