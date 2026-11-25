using Toarnbeike.Results.Collections;
using Toarnbeike.Results.Rules.Internals;

namespace Toarnbeike.Results.Rules;

/// <inheritdoc />
public abstract class Validator<T> : IValidator<T> where T : notnull
{
    /// <summary>
    /// Validates the specified value.
    /// </summary>
    /// <param name="value">The value to validate.</param>
    /// <returns>
    /// A <see cref="Result{T}"/> indicating whether the validation was successful or not.
    /// Uses a <see cref="ValidationFailureSummary"/> to aggregate all failures.
    /// </returns>
    public Result<T> Validate(T? value)
    {
        if (value is null)
        {
            return Result.Success(value);
        }

        var results = IterateRules(value);
        var failures = results.Failures().ToArray();
        if (failures.Length == 0)
        {
            return Result.Success(value);
        }

        return ValidationFailureSummaryTranslator.CreateValidationFailureSummary(failures, typeof(T).Name);
    }

    private readonly Lazy<IReadOnlyList<Func<T, IResult>>> _rules;

    protected Validator()
    {
        _rules = new(CreateRuleCollection, LazyThreadSafetyMode.ExecutionAndPublication);
    }

    private IReadOnlyList<Func<T, IResult>> CreateRuleCollection()
    {
        var rules = new RuleCollection<T>();
        RegisterRules(rules);
        return rules.Build();
    }

    /// <summary>
    /// Registers the validation rules for the validator.
    /// </summary>
    /// <param name="rules">The collection of validation rules to register.</param>
    protected abstract void RegisterRules(RuleCollection<T> rules);

    private IEnumerable<IResult> IterateRules(T value)
    {
        foreach (var rule in _rules.Value)
        {
            yield return rule(value);
        }
    }
}
