using System.Numerics;
using Toarnbeike.Rules.Tolerance;

namespace Toarnbeike.Rules.Extensions;

/// <summary>
/// Rule extensions for numeric types (int, double, float, decimal, etc.)
/// </summary>
public static class NumberExtensions
{
    extension<TProperty, TNumber>(RuleTarget<TProperty, TNumber> target)
        where TProperty : notnull
        where TNumber : INumber<TNumber>, IMinMaxValue<TNumber>
    {
        /// <summary>
        /// Rule that the provided number must be strictly greater than <paramref name="min"/>.
        /// </summary>
        /// <param name="min">The minimum value that the number must be greater than.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> GreaterThan(TNumber min, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value.CompareTo(min) > 0,
                    message ?? $"{propertyName} must be greater than {min}",
                    ("min", min)));
        }

        /// <summary>
        /// Rule that the provided number must be greater than or equal to <paramref name="min"/>.
        /// </summary>
        /// <param name="min">The minimum allowed value.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> AtLeast(TNumber min, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value.CompareTo(min) >= 0,
                    message ?? $"{propertyName} must be at least {min}",
                    ("min", min)));
        }

        /// <summary>
        /// Rule that the provided number must be at least <paramref name="min"/>, allowing for tolerance.
        /// </summary>
        /// <param name="min">The minimum value before applying tolerance.</param>
        /// <param name="tolerance">The non-negative amount allowed below the minimum.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> AtLeast(TNumber min, TNumber tolerance, string? message = null)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(tolerance);

            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value.CompareTo(ToleranceMath<TNumber>.Subtract(min, tolerance)) >= 0,
                    message ?? $"{propertyName} must be at least {min} with a tolerance of {tolerance}",
                    ("min", min),
                    ("tolerance", tolerance)));
        }

        /// <summary>
        /// Rule that the provided number must be less than or equal to <paramref name="max"/>.
        /// </summary>
        /// <param name="max">The maximum allowed value.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> AtMost(TNumber max, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value.CompareTo(max) <= 0,
                    message ?? $"{propertyName} must be at most {max}",
                    ("max", max)));
        }

        /// <summary>
        /// Rule that the provided number must be at most <paramref name="max"/>, allowing for tolerance.
        /// </summary>
        /// <param name="max">The maximum value before applying tolerance.</param>
        /// <param name="tolerance">The non-negative amount allowed above the maximum.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> AtMost(TNumber max, TNumber tolerance, string? message = null)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(tolerance);

            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value.CompareTo(ToleranceMath<TNumber>.Add(max, tolerance)) <= 0,
                    message ?? $"{propertyName} must be at most {max} with a tolerance of {tolerance}",
                    ("max", max),
                    ("tolerance", tolerance)));
        }

        /// <summary>
        /// Rule that the provided number must be strictly less than <paramref name="max"/>.
        /// </summary>
        /// <param name="max">The maximum value that the number must be less than.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> LessThan(TNumber max, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value.CompareTo(max) < 0,
                    message ?? $"{propertyName} must be less than {max}",
                    ("max", max)));
        }

        /// <summary>
        /// Rule that the provided number must be between <paramref name="min"/> and <paramref name="max"/>, inclusive.
        /// </summary>
        /// <param name="min">The minimum allowed value.</param>
        /// <param name="max">The maximum allowed value.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> Between(TNumber min, TNumber max, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value.CompareTo(min) >= 0 && value.CompareTo(max) <= 0,
                    message ?? $"{propertyName} must be between {min} and {max}",
                    ("min", min),
                    ("max", max)));
        }

        /// <summary>
        /// Rule that the provided number must be between <paramref name="min"/> and <paramref name="max"/>, allowing for tolerance.
        /// </summary>
        /// <param name="min">The minimum value before applying tolerance.</param>
        /// <param name="max">The maximum value before applying tolerance.</param>
        /// <param name="tolerance">The non-negative amount allowed beyond either bound.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> Between(TNumber min, TNumber max, TNumber tolerance, string? message = null)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(tolerance);

            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value.CompareTo(ToleranceMath<TNumber>.Subtract(min, tolerance)) >= 0 &&
                    value.CompareTo(ToleranceMath<TNumber>.Add(max, tolerance)) <= 0,
                    message ?? $"{propertyName} must be between {min} and {max} with a tolerance of {tolerance}",
                    ("min", min),
                    ("max", max),
                    ("tolerance", tolerance)));
        }

        /// <summary>
        /// Rule that the provided number must be within <paramref name="tolerance"/> of <paramref name="comparison"/>, inclusive.
        /// </summary>
        /// <param name="comparison">The value to compare against.</param>
        /// <param name="tolerance">The non-negative amount allowed on either side of the comparison value.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> EqualTo(TNumber comparison, TNumber tolerance, string? message = null)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(tolerance);

            return target.Apply((value, propertyName) =>
            new EvaluationResult(
                value.CompareTo(ToleranceMath<TNumber>.Subtract(comparison, tolerance)) >= 0 &&
                value.CompareTo(ToleranceMath<TNumber>.Add(comparison, tolerance)) <= 0,
                message ?? $"{propertyName} must be equal to {comparison} with a tolerance of {tolerance}",
                ("comparison", comparison),
                ("tolerance", tolerance)));
        }

        /// <summary>
        /// Rule that the provided number must be outside <paramref name="tolerance"/> of <paramref name="comparison"/>.
        /// </summary>
        /// <param name="comparison">The value to compare against.</param>
        /// <param name="tolerance">The non-negative amount excluded on either side of the comparison value.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> NotEqualTo(TNumber comparison, TNumber tolerance, string? message = null)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(tolerance);

            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value.CompareTo(ToleranceMath<TNumber>.Subtract(comparison, tolerance)) < 0 ||
                    value.CompareTo(ToleranceMath<TNumber>.Add(comparison, tolerance)) > 0,
                    message ?? $"{propertyName} must not be equal to {comparison} with a tolerance of {tolerance}",
                    ("comparison", comparison),
                    ("tolerance", tolerance)));
        }

        /// <summary>
        /// Rule that the provided number must be a multiple of <paramref name="factor"/>.
        /// </summary>
        /// <param name="factor">The nonzero factor that the number must be a multiple of.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> MultipleOf(TNumber factor, string? message = null)
        {
            ArgumentOutOfRangeException.ThrowIfZero(factor);

            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value % factor == TNumber.Zero,
                    message ?? $"{propertyName} must be a multiple of {factor}",
                    ("factor", factor)));
        }

        /// <summary>
        /// Rule that the provided number must be within <paramref name="tolerance"/> of a multiple of <paramref name="factor"/>.
        /// </summary>
        /// <param name="factor">The nonzero divisor used to calculate the remainder.</param>
        /// <param name="tolerance">The non-negative tolerance used to compare the remainder.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> MultipleOf(TNumber factor, TNumber tolerance, string? message = null)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(tolerance);
            ArgumentOutOfRangeException.ThrowIfZero(factor);

            return target.Apply((value, propertyName) =>
            {
                var remainder = TNumber.Abs(value % factor);
                var isValid = remainder <= tolerance || (TNumber.IsNegative(factor)
                    ? -remainder <= factor + tolerance
                    : tolerance >= factor || remainder >= factor - tolerance);
                return new EvaluationResult(
                    isValid,
                    message ?? $"{propertyName} must be a multiple of {factor} with a tolerance of {tolerance}",
                    ("factor", factor),
                    ("tolerance", tolerance));
            });
        }
    }
}