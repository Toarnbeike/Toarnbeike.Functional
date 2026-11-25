namespace Toarnbeike.Results.Checks.Evaluators;

/// <summary>
/// Evaluator that evaluates if a string is not whitespace or null.
/// </summary>
internal sealed class StringNotWhiteSpaceEvaluator : IEvaluator<string>
{
    /// <inheritdoc/>
    public EvaluationResult<string> Evaluate(string value, bool inverse = false)
    {
        var isNotEmpty = !string.IsNullOrWhiteSpace(value);
        return EvaluationResult<string>.Create(
            attemptedValue: value,
            isValid: inverse ? !isNotEmpty : isNotEmpty,
            evaluatorName: nameof(StringNotWhiteSpaceEvaluator),
            isInverted: inverse,
            details: []
        );
    }
}