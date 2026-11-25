namespace Toarnbeike.Results.Checks.Evaluators;

/// <summary>
/// Evaluator that evaluates if the value is less than the specified comparison.
/// The inverse parameter can be used to invert the evaluation result, allowing for "at least" checks.
/// </summary>
/// <typeparam name="TProperty">The type of the property to evaluate.</typeparam>
/// <param name="comparison">The value to compare against.</param>
internal sealed class LessThanEvaluator<TProperty>(TProperty comparison) : IEvaluator<TProperty>
    where TProperty : IComparable<TProperty>
{
    /// <inheritdoc/>
    public EvaluationResult<TProperty> Evaluate(TProperty value, bool inverse = false)
    {
        var isLessThan = value.CompareTo(comparison) < 0;
        return EvaluationResult<TProperty>.Create(
            attemptedValue: value,
            isValid: inverse ? !isLessThan : isLessThan,
            evaluatorName: nameof(LessThanEvaluator<>),
            isInverted: inverse,
            details: [("type", typeof(TProperty).Name), ("comparison", comparison)]
        );
    }
}
