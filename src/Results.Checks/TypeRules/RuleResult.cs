using Toarnbeike.Results.Checks.Evaluators;

namespace Toarnbeike.Results.Checks.TypeRules;

/// <summary>
/// Represents a delegate that evaluates a property of type <typeparamref name="TProperty"/> and returns a <see cref="RuleResult"/> indicating the outcome of the evaluation.
/// </summary>
/// <typeparam name="TProperty">The type of the property to evaluate.</typeparam>
/// <param name="value">The value of the property to evaluate.</param>
/// <returns>A <see cref="RuleResult"/> representing the outcome of the evaluation.</returns>
public delegate RuleResult RuleDelegate<in TProperty>(TProperty value);

/// <summary>
/// Result of a check. Contains a boolean indicating if the check passed and a message describing the potential failure.
/// </summary>
public record RuleResult
{
    /// <summary>
    /// Indicates whether the evaluation was successful.
    /// </summary>
    public bool IsValid { get; }

    /// <summary>
    /// Provides a message describing the failure reason, if failed.
    /// </summary>
    public string Message { get; }

    /// <summary>
    /// Stores the zero-based index of the collection element that was evaluated, if applicable.
    /// </summary>
    public int? CollectionIndex { get; init; }

    internal static RuleResult Create<TProperty>(string checkName, TProperty value, IEvaluator<TProperty> evaluator, bool inverted = false) where TProperty : notnull
    {
        var evaluationResult = evaluator.Evaluate(value, inverse: inverted);
        return Create(checkName, evaluationResult, value);
    }

    internal static RuleResult Create<TProperty>(string checkName, TProperty value, (IEvaluator<TProperty> evaluator, bool inverted)[] evaluators) where TProperty : notnull
    {
        var evaluationResults = evaluators
            .Select(e => e.evaluator.Evaluate(value, inverse: e.inverted));
        return Create(checkName, evaluationResults, value);
    }

    internal static RuleResult Create<TOriginal, TProperty>(string checkName, TOriginal originalValue, Func<TOriginal, TProperty> convertor, IEvaluator<TProperty> evaluator, bool inverted = false) 
        where TOriginal : notnull where TProperty : notnull
    {
        var evaluationResult = evaluator.Evaluate(convertor(originalValue), inverse: inverted);
        return Create(checkName, evaluationResult, originalValue);
    }

    private static RuleResult Create<TProperty>(string checkName, EvaluationResult<TProperty> evaluationResult, object originalValue)
    {
        if (evaluationResult.IsValid)
        {
            return new RuleResult(true, string.Empty);
        }

        var message = RuleMessageFormatter.FormatMessage(checkName, evaluationResult, originalValue);
        return new RuleResult(false, message);
    }

    private static RuleResult Create<TProperty>(string checkName, IEnumerable<EvaluationResult<TProperty>> evaluationResults, object originalValue)
    {
        var failedResults = evaluationResults.Where(r => !r.IsValid).ToList();
        if (failedResults.Count == 0)
        {
            return new RuleResult(true, string.Empty);
        }
        var message = RuleMessageFormatter.FormatMessage(checkName, failedResults, originalValue);
        return new RuleResult(false, message);
    }

    /// <summary>
    /// Format the provided propertyname using the collection index that was stored when applying the rule.
    /// </summary>
    internal string GetPropertyName(string? propertyName)
    {
        ArgumentNullException.ThrowIfNull(propertyName);
        return CollectionIndex is int index ? $"{propertyName}[{index}]" : propertyName;
    }

    private RuleResult(bool isValid, string message) =>
        (IsValid, Message) = (isValid, message);
}
