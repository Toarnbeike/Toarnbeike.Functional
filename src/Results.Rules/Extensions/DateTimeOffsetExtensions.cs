namespace Toarnbeike.Results.Rules.Extensions;

/// <summary>
/// Rule extensions for date and time values with offsets.
/// </summary>
public static class DateTimeOffsetExtensions
{
    extension<TProperty>(RuleTarget<TProperty, DateTimeOffset> target) where TProperty : notnull
    {
        /// <summary>
        /// Rule that the provided date and time must be on or before <paramref name="date"/>.
        /// </summary>
        /// <param name="date">The latest allowed date and time.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> OnOrBefore(DateTimeOffset date, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value <= date,
                    message ?? $"{propertyName} must be on or before {date}",
                    ("date", date)));
        }

        /// <summary>
        /// Rule that the provided date and time must be on or after <paramref name="date"/>.
        /// </summary>
        /// <param name="date">The earliest allowed date and time.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> OnOrAfter(DateTimeOffset date, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value >= date,
                    message ?? $"{propertyName} must be on or after {date}",
                    ("date", date)));
        }

        /// <summary>
        /// Rule that the provided date and time must be between <paramref name="startDate"/> and <paramref name="endDate"/>, inclusive.
        /// </summary>
        /// <param name="startDate">The earliest allowed date and time.</param>
        /// <param name="endDate">The latest allowed date and time.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> Between(DateTimeOffset startDate, DateTimeOffset endDate, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value >= startDate && value <= endDate,
                    message ?? $"{propertyName} must be between {startDate} and {endDate}",
                    ("startDate", startDate),
                    ("endDate", endDate)));
        }
    }
}
