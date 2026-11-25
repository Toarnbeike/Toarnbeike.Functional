using System.Numerics;

namespace Toarnbeike.Results.Checks.Evaluators;

/// <summary>
/// Evaluator that evaluates if the value is a multiple of the specified factor.
/// </summary>
/// <typeparam name="TNumber">The type of the number to evaluate.</typeparam>
/// <param name="factor">The value to compare against.</param>
internal sealed class MultipleOfEvaluator<TNumber>(TNumber factor) : IEvaluator<TNumber>
    where TNumber : struct, INumber<TNumber>
{
    /// <inheritdoc/>
    public EvaluationResult<TNumber> Evaluate(TNumber value, bool inverse = false)
    {
        var isMultipleOf = value % factor == TNumber.Zero;
        return EvaluationResult<TNumber>.Create(
            attemptedValue: value,
            isValid: inverse ? !isMultipleOf : isMultipleOf,
            evaluatorName: nameof(MultipleOfEvaluator<>),
            isInverted: inverse,
            details: [("type", typeof(TNumber).Name), ("factor", factor)]
        );
    }
}