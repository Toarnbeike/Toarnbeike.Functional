namespace Toarnbeike.Results.Rules.Extensions;

/// <summary>
/// Rule extensions for objects.
/// </summary>
public static class ObjectExtensions
{
    extension<TProperty, TObject>(RuleTarget<TProperty, TObject> target)
        where TProperty : notnull
        where TObject : class
    {
        /// <summary>
        /// Rule that the provided object must equal <paramref name="other"/> using the default equality comparer.
        /// </summary>
        /// <param name="other">The object to compare against.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> Equal(TObject other, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    EqualityComparer<TObject>.Default.Equals(value, other),
                    message ?? $"{propertyName} must be equal to the specified object",
                    ("other", other)));
        }

        /// <summary>
        /// Rule that the provided object must not equal <paramref name="other"/> using the default equality comparer.
        /// </summary>
        /// <param name="other">The object to compare against.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> NotEqual(TObject other, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    !EqualityComparer<TObject>.Default.Equals(value, other),
                    message ?? $"{propertyName} must not be equal to the specified object",
                    ("other", other)));
        }

        /// <summary>
        /// Rule that the provided object must satisfy <paramref name="predicate"/>.
        /// </summary>
        /// <param name="predicate">The condition that the object must satisfy.</param>
        /// <param name="message">The failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> Must(Func<TObject, bool> predicate, string message)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(predicate(value), message));
        }

        /// <summary>
        /// Rule that the provided object must not satisfy <paramref name="predicate"/>.
        /// </summary>
        /// <param name="predicate">The condition that the object must not satisfy.</param>
        /// <param name="message">The failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> MustNot(Func<TObject, bool> predicate, string message)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(!predicate(value), message));
        }
    }
}