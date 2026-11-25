using Toarnbeike.Results.Checks.Evaluators;

namespace Toarnbeike.Results.Checks.TypeRules;

public static class BoolRules
{
    /// <summary>
    /// Verifies that the boolean value is true.
    /// </summary>
    /// <returns>A RuleDelegate that evaluates the boolean value.</returns>
    public static RuleDelegate<bool> IsTrue() => value =>
        RuleResult.Create("Bool.IsTrue", value, new EqualityEvaluator<bool>(true));

    /// <summary>
    /// Verifies that the boolean value is false.
    /// </summary>
    /// <returns>A RuleDelegate that evaluates the boolean value.</returns>
    public static RuleDelegate<bool> IsFalse() => value =>
        RuleResult.Create("Bool.IsFalse", value, new EqualityEvaluator<bool>(false));
}