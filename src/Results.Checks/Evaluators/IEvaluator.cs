using Toarnbeike.Results.Checks.Evaluators;

namespace Toarnbeike.Results.Checks;

/// <summary>
/// Defines a contract for evaluating a property of type <typeparamref name="TProperty"/> and returning an <see cref="EvaluationResult"/> indicating the outcome of the evaluation.
/// </summary>
/// <typeparam name="TProperty">The type of the property to evaluate.</typeparam>
internal interface IEvaluator<TProperty>
{
    /// <summary>
    /// Evaluates the specified property value and returns an <see cref="EvaluationResult{TProperty}"/> indicating whether the evaluation was successful or not.
    /// </summary>
    /// <param name="value">The property value to evaluate.</param>
    /// <param name="inverse">Should the evaluation be inverted.</param>
    /// <returns>An <see cref="EvaluationResult{TProperty}"/> indicating the outcome of the evaluation.</returns>
    EvaluationResult<TProperty> Evaluate(TProperty value, bool inverse = false);
}
