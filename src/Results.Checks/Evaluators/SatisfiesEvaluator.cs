namespace Toarnbeike.Results.Checks.Evaluators;

/// <summary>
/// Evaluator that evaluates if the value satisfies a given predicate.
/// </summary>
/// <typeparam name="TProperty">The type of the property to evaluate.</typeparam>
/// <param name="predicate">The predicate to evaluate the value against.</param>
internal sealed class SatisfiesEvaluator<TProperty>(Func<TProperty, bool> predicate) : IEvaluator<TProperty>
{
    /// <inheritdoc/>
    public EvaluationResult<TProperty> Evaluate(TProperty value, bool inverse = false)
    {
        var satisfies = predicate(value);
        return EvaluationResult<TProperty>.Create(
            attemptedValue: value,
            isValid: inverse ? !satisfies : satisfies,
            evaluatorName: nameof(SatisfiesEvaluator<>),
            isInverted: inverse,
            details: [("type", typeof(TProperty).Name)]
        );
    }
}