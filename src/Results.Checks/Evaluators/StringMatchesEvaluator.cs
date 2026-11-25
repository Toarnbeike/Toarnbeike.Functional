using System.Text.RegularExpressions;

namespace Toarnbeike.Results.Checks.Evaluators;

/// <summary>
/// Evaluator that evaluates if the string value matches the specified regex pattern.
/// </summary>
/// <param name="pattern">The regex pattern to match against.</param>
internal sealed class StringMatchesEvaluator(string pattern) : IEvaluator<string>
{
    /// <inheritdoc/>
    public EvaluationResult<string> Evaluate(string value, bool inverse = false)
    {
        var isMatch = Regex.IsMatch(value, pattern, RegexOptions.None, TimeSpan.FromSeconds(1));
        return EvaluationResult<string>.Create(
            attemptedValue: value,
            isValid: inverse ? !isMatch : isMatch,
            evaluatorName: nameof(StringMatchesEvaluator),
            isInverted: inverse,
            details: [("pattern", pattern)]
        );
    }
}