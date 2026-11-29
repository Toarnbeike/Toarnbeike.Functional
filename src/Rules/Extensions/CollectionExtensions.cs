namespace Toarnbeike.Rules.Extensions;

/// <summary>
/// Rule extensions for collections (IEnumerable types).
/// </summary>
public static class CollectionExtensions
{
    extension<TProperty, TItem>(RuleTarget<TProperty, IEnumerable<TItem>> target)
        where TProperty : notnull
    {
        /// <summary>
        /// Rule that the provided collection must contain at least one item.
        /// </summary>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> NotEmpty(string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value.Any(),
                    message ?? $"{propertyName} cannot be empty"));
        }

        /// <summary>
        /// Rule that the provided collection must contain at least <paramref name="minCount"/> items.
        /// </summary>
        /// <param name="minCount">The minimum allowed item count.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> HasAtLeast(int minCount, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value.Count() >= minCount,
                    message ?? $"{propertyName} must contain at least {minCount} items",
                    ("minCount", minCount)));
        }

        /// <summary>
        /// Rule that the provided collection must contain at most <paramref name="maxCount"/> items.
        /// </summary>
        /// <param name="maxCount">The maximum allowed item count.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> HasAtMost(int maxCount, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value.Count() <= maxCount,
                    message ?? $"{propertyName} must contain at most {maxCount} items",
                    ("maxCount", maxCount)));
        }

        /// <summary>
        /// Rule that the provided collection must contain between <paramref name="minCount"/> and <paramref name="maxCount"/> items, inclusive.
        /// </summary>
        /// <param name="minCount">The minimum allowed item count.</param>
        /// <param name="maxCount">The maximum allowed item count.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> HasBetween(int minCount, int maxCount, string? message = null)
        {
            return target.Apply((value, propertyName) =>
            {
                var count = value.Count();
                return new EvaluationResult(
                    count >= minCount && count <= maxCount,
                    message ?? $"{propertyName} must contain between {minCount} and {maxCount} items",
                    ("minCount", minCount),
                    ("maxCount", maxCount));
            });
        }

        /// <summary>
        /// Rule that the provided collection must contain <paramref name="expected"/>.
        /// </summary>
        /// <param name="expected">The item that must be present.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> Contains(TItem expected, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value.Contains(expected),
                    message ?? $"{propertyName} must contain the item '{expected}'",
                    ("expected", expected)));
        }

        /// <summary>
        /// Rule that the provided collection must not contain <paramref name="unexpected"/>.
        /// </summary>
        /// <param name="unexpected">The item that must not be present.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> NotContains(TItem unexpected, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    !value.Contains(unexpected),
                    message ?? $"{propertyName} must not contain the item '{unexpected}'",
                    ("unexpected", unexpected)));
        }
    }
}
