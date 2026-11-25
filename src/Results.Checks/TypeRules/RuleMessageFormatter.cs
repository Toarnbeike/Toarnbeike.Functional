using Toarnbeike.Results.Checks.Evaluators;

namespace Toarnbeike.Results.Checks.TypeRules;

public static class RuleMessageFormatter
{
    public static string FormatMessage<TProperty>(string checkName, EvaluationResult<TProperty> evaluationResult, object originalValue)
    {
        var attemptedValue = evaluationResult.AttemptedValue;
        var evaluatorName = evaluationResult.Evaluator;
        var isInverted = evaluationResult.IsInverted;
        // Format the message based on the provided information
        return $"Check '{checkName}' failed for value '{originalValue}'. Evaluator: '{evaluatorName}', Attempted Value: '{attemptedValue}', Inverted: {isInverted}.";
    }

    public static string FormatMessage<TProperty>(string checkName, IEnumerable<EvaluationResult<TProperty>> evaluationResults, object originalValue)
    {
        var failedResults = evaluationResults.Where(r => !r.IsValid).ToList();
        var messages = failedResults.Select(r => FormatMessage(checkName, r, originalValue));
        return string.Join(Environment.NewLine, messages);
    }
}