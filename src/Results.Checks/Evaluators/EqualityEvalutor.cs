namespace Toarnbeike.Results.Checks.Evaluators;

/// <summary>
/// Evaluator that evaluates equality between a property value and an expected value.
/// The inverse parameter can be used to invert the evaluation result, allowing for "not equal" checks.
/// </summary>
/// <typeparam name="TProperty">The type of the property to evaluate.</typeparam>
/// <param name="expectedValue">The expected value to compare against.</param>
internal sealed class EqualityEvaluator<TProperty>(TProperty expectedValue) : IEvaluator<TProperty>
    where TProperty : notnull
{
    /// <inheritdoc/>
    public EvaluationResult<TProperty> Evaluate(TProperty value, bool inverse = false)
    {
        var isEqual = EqualityComparer<TProperty>.Default.Equals(value, expectedValue);
        return EvaluationResult<TProperty>.Create(
            attemptedValue: value,
            isValid: inverse ? !isEqual : isEqual,
            evaluatorName: nameof(EqualityEvaluator<>),
            isInverted: inverse,
            details: [("type", typeof(TProperty).Name), ("expected", expectedValue)]
        );
    }
}
