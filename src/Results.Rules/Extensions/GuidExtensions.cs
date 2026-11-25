namespace Toarnbeike.Results.Rules.Extensions;

/// <summary>
/// Rule extensions for GUID values.
/// </summary>
public static class GuidExtensions
{
    extension<TProperty>(RuleTarget<TProperty, Guid> target) where TProperty : notnull
    {
        /// <summary>
        /// Rule that the provided GUID must not be empty.
        /// </summary>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> NotEmpty(string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value != Guid.Empty,
                    message ?? $"{propertyName} cannot be an empty GUID"));
        }

        /// <summary>
        /// Rule that the provided GUID must have the specified <paramref name="version"/>.
        /// </summary>
        /// <param name="version">The required GUID version.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> Version(int version, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    value.Version == version,
                    message ?? $"{propertyName} must be a version {version} GUID",
                    ("version", version)));
        }
    }
}
