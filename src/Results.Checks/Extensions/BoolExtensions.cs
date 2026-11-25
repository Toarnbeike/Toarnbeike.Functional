using Toarnbeike.Results.Checks.TypeRules;

namespace Toarnbeike.Results.Checks.Extensions;

public static class BoolExtensions
{
    extension(RuleTarget<bool> target)
    {
        /// <summary>
        /// Verifies that the target boolean value is true.
        /// </summary>
        /// <param name="message">An optional custom failure message.</param>
        /// <returns>A result representing whether the target boolean value is true.</returns>
        public Result IsTrue(string? message = null) =>
            target.Apply(BoolRules.IsTrue(), message);

        /// <summary>
        /// Verifies that the target boolean value is false.
        /// </summary>
        /// <param name="message">An optional custom failure message.</param>
        /// <returns>A result representing whether the target boolean value is false.</returns>
        public Result IsFalse(string? message = null) =>
            target.Apply(BoolRules.IsFalse(), message);
    }
}