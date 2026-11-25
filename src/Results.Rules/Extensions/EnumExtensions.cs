namespace Toarnbeike.Results.Rules.Extensions;

/// <summary>
/// Rule extensions for enum values.
/// </summary>
public static class EnumExtensions
{
    extension<TProperty, TEnum>(RuleTarget<TProperty, TEnum> target)
        where TProperty : notnull
        where TEnum : struct, Enum
    {
        /// <summary>
        /// Rule that the provided value must be defined in the enum.
        /// </summary>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> IsDefined(string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    Enum.IsDefined(value),
                    message ?? $"{propertyName} must be a defined value of the enum {typeof(TEnum).Name}",
                    ("enumType", typeof(TEnum))));
        }

        /// <summary>
        /// Rule that the provided enum value must be one of <paramref name="validValues"/>.
        /// </summary>
        /// <param name="validValues">The allowed enum values.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> OneOf(TEnum[] validValues, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    validValues.Contains(value),
                    message ?? $"{propertyName} must be one of the specified valid values: {string.Join(", ", validValues)}",
                    ("validValues", validValues)));
        }

        /// <summary>
        /// Rule that the provided enum value must not be one of <paramref name="invalidValues"/>.
        /// </summary>
        /// <param name="invalidValues">The disallowed enum values.</param>
        /// <param name="message">The custom failure message.</param>
        /// <returns>The result of the evaluation.</returns>
        public Result<TProperty> NotOneOf(TEnum[] invalidValues, string? message = null)
        {
            return target.Apply((value, propertyName) =>
                new EvaluationResult(
                    !invalidValues.Contains(value),
                    message ?? $"{propertyName} must not be one of the specified invalid values: {string.Join(", ", invalidValues)}",
                    ("invalidValues", invalidValues)));
        }
    }
}
