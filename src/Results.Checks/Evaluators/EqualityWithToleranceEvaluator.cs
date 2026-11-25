using System.Numerics;
using Toarnbeike.Results.Checks.Tolerance;

namespace Toarnbeike.Results.Checks.Evaluators;

/// <summary>
/// Evaluator that evaluates if the value is equal to the specified comparison, considering a tolerance.
/// The inverse parameter can be used to invert the result, allowing for NotEqualWithTolerance checks.
/// </summary>
/// <typeparam name="TValue">The type of the value to evaluate.</typeparam>
/// <param name="comparison">The value to compare against.</param>
/// <param name="tolerance">The tolerance for comparing. This value must be greater than or equal to zero.</param>
internal sealed class EqualityWithToleranceEvaluator<TValue>(TValue comparison, TValue tolerance) : IEvaluator<TValue>
    where TValue : struct, INumber<TValue>, IMinMaxValue<TValue>
{
    /// <inheritdoc/>
    public EvaluationResult<TValue> Evaluate(TValue value, bool inverse = false)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(tolerance);
        var lowerbound = ToleranceMath<TValue>.Subtract(comparison, tolerance);
        var upperbound = ToleranceMath<TValue>.Add(comparison, tolerance);
        var isEqualWithTolerance = value.CompareTo(lowerbound) >= 0 && value.CompareTo(upperbound) <= 0;
        return EvaluationResult<TValue>.Create(
            attemptedValue: value,
            isValid: inverse ? !isEqualWithTolerance : isEqualWithTolerance,
            evaluatorName: nameof(EqualityWithToleranceEvaluator<>),
            isInverted: inverse,
            details: [
                ("type", typeof(TValue).Name), 
                ("comparison", comparison),
                ("lowerBound", lowerbound),
                ("upperBound", upperbound),
                ("tolerance", tolerance)
                ]);
    }
}