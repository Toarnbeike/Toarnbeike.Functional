namespace Toarnbeike.Results.Rules.Extensions;

/// <summary>
/// Rule extensions for time spans.
/// </summary>
public static class TimeSpanExtensions
{
    extension<TProperty>(RuleTarget<TProperty, TimeSpan> target) where TProperty : notnull
    {
        /// <summary>
        /// Rule that the provided time span must be at least <paramref name="min"/>.
        /// </summary>
        /// <param name="min">The minimum allowed time span.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> AtLeast(TimeSpan min, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value >= min,
                    message ?? $"{propertyName} must be at least {min}",
                    ("min", min)));
        }

        /// <summary>
        /// Rule that the provided time span must be at most <paramref name="max"/>.
        /// </summary>
        /// <param name="max">The maximum allowed time span.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> AtMost(TimeSpan max, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value <= max,
                    message ?? $"{propertyName} must be at most {max}",
                    ("max", max)));
        }

        /// <summary>
        /// Rule that the provided time span must be between <paramref name="min"/> and <paramref name="max"/>, inclusive.
        /// </summary>
        /// <param name="min">The minimum allowed time span.</param>
        /// <param name="max">The maximum allowed time span.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> Between(TimeSpan min, TimeSpan max, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value >= min && value <= max,
                    message ?? $"{propertyName} must be between {min} and {max}",
                    ("min", min),
                    ("max", max)));
        }

        /// <summary>
        /// Rule that the provided time span must be within <paramref name="tolerance"/> of <paramref name="expected"/>, inclusive.
        /// </summary>
        /// <param name="expected">The time span to compare against.</param>
        /// <param name="tolerance">The amount allowed on either side of the expected time span.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> Around(TimeSpan expected, TimeSpan tolerance, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value >= expected - tolerance && value <= expected + tolerance,
                    message ?? $"{propertyName} must be around {expected} with a tolerance of {tolerance}",
                    ("expected", expected),
                    ("tolerance", tolerance)));
        }
    }
}
