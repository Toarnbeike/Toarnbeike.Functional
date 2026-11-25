namespace Toarnbeike.Results.Checks.Evaluators;

/// <summary>
/// Evaluator that evaluates if the enum value is one of the specified comparison values.
/// </summary>
/// <typeparam name="TEnum">The type of the enumeration.</typeparam>
/// <param name="comparisons">The values to compare against.</param>
internal sealed class EnumIsOneOfEvaluator<TEnum>(TEnum[] comparisons) : IEvaluator<TEnum> 
    where TEnum : struct, Enum
{
    /// <inheritdoc/>
    public EvaluationResult<TEnum> Evaluate(TEnum value, bool inverse = false)
    {
        var isOneOf = comparisons.Contains(value);
        return EvaluationResult<TEnum>.Create(
            attemptedValue: value,
            isValid: inverse ? !isOneOf : isOneOf,
            evaluatorName: nameof(EnumIsOneOfEvaluator<>),
            isInverted: inverse,
            details: [("type", typeof(TEnum).Name), ("comparisonValues", string.Join(", ", comparisons.Select(v => v.ToString())))]
        );
    }
}