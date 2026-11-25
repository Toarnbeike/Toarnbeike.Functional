namespace Toarnbeike.Results.Rules;

/// <summary>
/// Result of a single evaluation
/// </summary>
/// <param name="IsValid">Indicates whether the evaluation was successful.</param>
/// <param name="Message">The failure message.</param>
/// <param name="EvaluationContext">Additional context for the evaluation, which can be used in the Message.</param>
public record EvaluationResult(bool IsValid, string Message, params (string key, object? value)[] EvaluationContext);