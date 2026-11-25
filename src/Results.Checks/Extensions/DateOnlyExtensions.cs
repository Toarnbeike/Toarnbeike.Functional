using Toarnbeike.Results.Checks.TypeRules;

namespace Toarnbeike.Results.Checks.Extensions;

/// <summary>
/// Provides fluent validation operations for <see cref="DateOnly"/> values on an <see cref="RuleTarget{T, DateOnly}"/>.
/// </summary>
/// <remarks>Supports minimum, maximum, and range comparisons.</remarks>
public static class DateOnlyExtensions
{
    /// <typeparam name="T">The type associated with the rule target and validation result.</typeparam>
    /// <param name="target">The rule target for <see cref="DateOnly"/> values.</param>
    extension(RuleTarget<DateOnly> target)
    {
        /// <summary>
        /// Verifies that the date is on or after the specified minimum.
        /// </summary>
        /// <param name="min">The minimum allowed date.</param>
        /// <param name="message">An optional custom failure message.</param>
        /// <returns>A result representing whether the target date is on or after the specified minimum.</returns>
        public Result OnOrAfter(DateOnly min, string? message = null) =>
            target.Apply(DateRules.OnOrAfter(min), message);

        /// <summary>
        /// Verifies that the date is on or before the specified maximum.
        /// </summary>
        /// <param name="max">The maximum allowed date.</param>
        /// <param name="message">An optional custom failure message.</param>
        /// <returns>A result representing whether the target date is on or before the specified maximum.</returns>
        public Result OnOrBefore(DateOnly max, string? message = null) =>
            target.Apply(DateRules.OnOrBefore(max), message);

        /// <summary>
        /// Verifies that the date is between the specified minimum and maximum.
        /// </summary>
        /// <param name="min">The minimum allowed date.</param>
        /// <param name="max">The maximum allowed date.</param>
        /// <param name="message">An optional custom failure message.</param>
        /// <returns>A result representing whether the target date is between the specified minimum and maximum.</returns>
        public Result Between(DateOnly min, DateOnly max, string? message = null) =>
            target.Apply(DateRules.Between(min, max), message);

        /// <summary>
        /// Verifies that the date is in the future (inclusive).
        /// </summary>
        /// <param name="message">An optional custom failure message.</param>
        /// <returns>A result representing whether the target date on or after today.</returns>
        /// <remarks>Uses the UtcNow provider configured in the <see cref="RuleContext"/> to get the current date.</remarks>
        public Result Future(string? message = null) =>
            target.Apply(DateRules.Future<DateOnly>(), message);

        /// <summary>
        /// Verifies that the date is in the past (inclusive).
        /// </summary>
        /// <param name="message">An optional custom failure message.</param>
        /// <returns>A result representing whether the target date on or before today.</returns>
        /// <remarks>Uses the UtcNow provider configured in the <see cref="RuleContext"/> to get the current date.</remarks>
        public Result Past(string? message = null) =>
            target.Apply(DateRules.Past<DateOnly>(), message);

        /// <summary>
        /// Verifies that the date is within the specified number of days in the future (inclusive).
        /// </summary>
        /// <param name="days">The number of days in the future the date must be within.</param>
        /// <param name="message">An optional custom failure message.</param>
        /// <returns>A result representing whether the target date is within the specified number of days in the future.</returns>
        /// <remarks>Uses the UtcNow provider configured in the <see cref="RuleContext"/> to get the current date.</remarks>
        public Result WithinFuture(int days, string? message = null) =>
            target.Apply(DateRules.WithinFuture(days), message);

        /// <summary>
        /// Verifies that the date is within the specified number of days in the past (inclusive).
        /// </summary>
        /// <param name="days">The number of days in the past the date must be within.</param>
        /// <param name="message">An optional custom failure message.</param>
        /// <returns>A result representing whether the target date is within the specified number of days in the past.</returns>
        /// <remarks>Uses the UtcNow provider configured in the <see cref="RuleContext"/> to get the current date.</remarks>
        public Result WithinPast(int days, string? message = null) =>
            target.Apply(DateRules.WithinPast(days), message);
    }
}