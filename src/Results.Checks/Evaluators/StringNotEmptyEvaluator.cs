namespace Toarnbeike.Results.Checks.Evaluators;

/// <summary>
/// Evaluator that evaluates if a string is not empty or null.
/// </summary>
internal sealed class StringNotEmptyEvaluator : IEvaluator<string>
{
    /// <inheritdoc/>
    public EvaluationResult<string> Evaluate(string value, bool inverse = false)
    {
        var isNotEmpty = !string.IsNullOrEmpty(value);
        return EvaluationResult<string>.Create(
            attemptedValue: value,
            isValid: inverse ? !isNotEmpty : isNotEmpty,
            evaluatorName: nameof(StringNotEmptyEvaluator),
            isInverted: inverse,
            details: []
        );
    }
}
