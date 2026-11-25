using System.Numerics;
using Toarnbeike.Results.Checks.Tolerance;

namespace Toarnbeike.Results.Checks.Evaluators;

/// <summary>
/// Evaluator that evaluates if the value is at least the specified comparison, considering a tolerance.
/// The inverse parameter can be used check for AtMostWithTolerance.
/// </summary>
/// <remarks>
/// Due to the tolerance, the term inverse here is used loosely, and is considered the speech term inverse, not the mathematical inverse.
/// Consider the value 0.95, it is both >= 1 given a tolerance of 0.1, and <= 1 given that same tolerance.
/// </remarks>
/// <typeparam name="TValue">The type of the value to evaluate.</typeparam>
/// <param name="comparison">The value to compare against.</param>
/// <param name="tolerance">The tolerance for comparing. This value must be greater than or equal to zero.</param>
internal sealed class AtLeastWithToleranceEvaluator<TValue>(TValue comparison, TValue tolerance) : IEvaluator<TValue>
     where TValue : struct, INumber<TValue>, IMinMaxValue<TValue>
{
    /// <inheritdoc/>
    public EvaluationResult<TValue> Evaluate(TValue value, bool inverse = false)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(tolerance);

        var adjustedDownComparison = ToleranceMath<TValue>.Subtract(comparison, tolerance);
        var adjustedUpComparison = ToleranceMath<TValue>.Add(comparison, tolerance);

        var isAtLeastWithTolerance = value.CompareTo(adjustedDownComparison) >= 0;
        var isAtMostWithTolerance = value.CompareTo(adjustedUpComparison) <= 0;

        return EvaluationResult<TValue>.Create(
            attemptedValue: value,
            isValid: inverse ? isAtMostWithTolerance : isAtLeastWithTolerance,
            evaluatorName: "AtLeastWithToleranceEvaluator",
            isInverted: inverse,
            details: [
                ("type", typeof(TValue).Name),
                ("comparison", comparison),
                ("adjustedDownComparison", adjustedDownComparison),
                ("adjustedUpComparison", adjustedUpComparison),
                ("tolerance", tolerance)
                ]);
    }
}
