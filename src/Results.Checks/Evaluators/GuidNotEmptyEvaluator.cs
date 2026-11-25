namespace Toarnbeike.Results.Checks.Evaluators;

/// <summary>
/// Evaluator that evaluates that the guid value is not empty (i.e., not equal to Guid.Empty)
/// </summary>
internal sealed class GuidNotEmptyEvaluator : IEvaluator<Guid>
{
    /// <inheritdoc/>
    public EvaluationResult<Guid> Evaluate(Guid value, bool inverse = false)
    {
        var isNotEmpty = value != Guid.Empty;
        return EvaluationResult<Guid>.Create(
            attemptedValue: value,
            isValid: inverse ? !isNotEmpty : isNotEmpty,
            evaluatorName: nameof(GuidNotEmptyEvaluator),
            isInverted: inverse,
            details: []
        );
    }
}