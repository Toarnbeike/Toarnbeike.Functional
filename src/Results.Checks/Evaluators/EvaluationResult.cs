namespace Toarnbeike.Results.Checks.Evaluators;

/// <summary>
/// Represents the result of evaluating a property.
/// </summary>
/// <typeparam name="TProperty">The type of the property that was evaluated.</typeparam>
public record EvaluationResult<TProperty>
{
    /// <summary>
    /// Boolean indicating if the evaluation was successful.
    /// </summary>
    public bool IsValid { get; }

    /// <summary>
    /// The value that was evaluated.
    /// </summary>
    public TProperty AttemptedValue { get; }

    /// <summary>
    /// Name of the evaluator that performed the evaluation.
    /// </summary>
    public string Evaluator { get; }

    /// <summary>
    /// Boolean indicating if the evaluation was performed inverted.
    /// </summary>
    public bool IsInverted { get; }

    /// <summary>
    /// Read-only dictionary containing evaluation details, such as the attempted value and any other relevant information.
    /// </summary>
    public IReadOnlyDictionary<string, object?> EvaluationDetails { get; }

    /// <summary>
    /// Creates a new instance of <see cref="EvaluationResult{TProperty}"/> with the specified attempted value, validation result, and additional details.
    /// </summary>
    /// <param name="attemptedValue">The value that was attempted to be validated.</param>
    /// <param name="isValid">A value indicating whether the evaluation was successful.</param>
    /// <param name="details">Additional details about the evaluation.</param>
    /// <returns>An <see cref="EvaluationResult{TProperty}"/> representing the outcome of the evaluation.</returns>
    internal static EvaluationResult<TProperty> Create(TProperty attemptedValue, bool isValid, string evaluatorName, bool isInverted, (string, object)[] details)
    {
        var evaluationDetails = new Dictionary<string, object?>();

        foreach (var (key, value) in details)
        {
            evaluationDetails[key] = value;
        }

        return new EvaluationResult<TProperty>(attemptedValue, isValid, evaluatorName, isInverted, evaluationDetails);
    }

    private EvaluationResult(TProperty attemptedValue, bool isValid, string evaluator, bool isInverted, Dictionary<string, object?> evaluationDetails) =>
        (AttemptedValue, IsValid, Evaluator, IsInverted, EvaluationDetails) = (attemptedValue, isValid, evaluator, isInverted, evaluationDetails);
}
