using System.Text.RegularExpressions;

namespace Toarnbeike.Results.Rules.Extensions;

/// <summary>
/// Rule extensions for string types.
/// </summary>
public static class StringExtensions
{
    extension<TProperty>(RuleTarget<TProperty, string> ruleTarget) where TProperty : notnull
    {
        /// <summary>
        /// Rule that the provided string must not be null or empty.
        /// </summary>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> NotEmpty(string? message = null)
        {
            return ruleTarget.Apply((value, propertyName) =>
                new EvaluationResult(
                    !string.IsNullOrEmpty(value),
                    message ?? $"{propertyName} cannot be null or empty"));
        }

        /// <summary>
        /// Rule that the provided string must not be null, empty, or whitespace.
        /// </summary>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> NotWhitespace(string? message = null)
        {
            return ruleTarget.Apply((value, propertyName) =>
                new EvaluationResult(
                    !string.IsNullOrWhiteSpace(value),
                    message ?? $"{propertyName} cannot be null or whitespace"));
        }

        /// <summary>
        /// Rule that the provided string must have at least <paramref name="minLength"/> characters.
        /// </summary>
        /// <param name="minLength">The minimum allowed length.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> MinLength(int minLength, string? message = null)
        {
            return ruleTarget.Apply((value, propertyName) =>
                new EvaluationResult(
                    value.Length >= minLength,
                    message ?? $"{propertyName} must be at least {minLength} characters long",
                    ("minLength", minLength)));
        }

        /// <summary>
        /// Rule that the provided string must have at most <paramref name="maxLength"/> characters.
        /// </summary>
        /// <param name="maxLength">The maximum allowed length.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> MaxLength(int maxLength, string? message = null)
        {
            return ruleTarget.Apply((value, propertyName) =>
                new EvaluationResult(
                    value.Length <= maxLength,
                    message ?? $"{propertyName} must be at most {maxLength} characters long",
                    ("maxLength", maxLength)));
        }

        /// <summary>
        /// Rule that the provided string length must be between <paramref name="minLength"/> and <paramref name="maxLength"/>, inclusive.
        /// </summary>
        /// <param name="minLength">The minimum allowed length.</param>
        /// <param name="maxLength">The maximum allowed length.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> LengthBetween(int minLength, int maxLength, string? message = null)
        {
            return ruleTarget.Apply((value, propertyName) =>
                new EvaluationResult(
                    value.Length >= minLength && value.Length <= maxLength,
                    message ?? $"{propertyName} must be between {minLength} and {maxLength} characters long",
                    ("minLength", minLength),
                    ("maxLength", maxLength)));
        }

        /// <summary>
        /// Rule that the provided string must match <paramref name="pattern"/>.
        /// </summary>
        /// <param name="pattern">The regular expression pattern to match.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> MatchesRegex(string pattern, string? message = null)
        {
            return ruleTarget.Apply((value, propertyName) =>
                new EvaluationResult(
                    Regex.IsMatch(value, pattern, RegexOptions.None, TimeSpan.FromSeconds(1)),
                    message ?? $"{propertyName} must match the regex pattern '{pattern}'",
                    ("pattern", pattern)));
        }
    }
}
