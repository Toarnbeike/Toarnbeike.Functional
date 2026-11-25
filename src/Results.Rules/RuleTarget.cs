namespace Toarnbeike.Results.Rules;

/// <summary>
/// Target of a Rule to apply to.
/// </summary>
/// <typeparam name="TProperty">The type of the property that is returned as <see cref="Result{TProperty}"/></typeparam>
/// <typeparam name="TEvaluation">The type of the rule evaluation.</typeparam>
/// <param name="Selector">Selector for the property</param>
/// <param name="Evaluations">Function to determine the evaluation property or properties.</param>
/// <param name="PropertyName">The name of the property that is evaluated.</param>
/// <param name="FailureWhenNoEvaluations">Optional failure that is returned if the <paramref name="Evaluations"/> function yields no evaluations.</param>
public readonly record struct RuleTarget<TProperty, TEvaluation>(
    Func<TProperty> Selector,
    Func<TProperty, IEnumerable<TEvaluation>> Evaluations,
    string PropertyName,
    Failure? FailureWhenNoEvaluations = null) where TProperty : notnull
{
    /// <summary>
    /// Apply the evaluation function on the target.
    /// </summary>
    /// <param name="evaluation">Function to determine the evaluation result from the evaluated value.</param>
    internal Result<TProperty> Apply(Func<TEvaluation, string, EvaluationResult> evaluation)
    {
        var property = Selector();
        var name = PropertyName;
        var evaluationResults = Evaluations(property)
            .Select(value => evaluation(value, name))
            .ToArray();

        if (evaluationResults.Length == 0)
        {
            return FailureWhenNoEvaluations is not null
                ? FailureWhenNoEvaluations
                : property;
        }

        if (evaluationResults.All(result => result.IsValid))
        {
            return Result.Success(property);
        }

        if (evaluationResults.Length == 1)
        {
            var result = evaluationResults[0];
            return new RuleFailure(PropertyName, result.Message, null);
        }

        var failures = new List<RuleFailure>();
        for (int i = 0; i < evaluationResults.Length; i++)
        {
            var result = evaluationResults[i];
            if (!result.IsValid)
            {
                failures.Add(new RuleFailure(PropertyName, result.Message, i));
            }
        }

        return failures.Count switch
        {
            0 => property,
            1 => failures[0],
            _ => new AggregateFailure(failures)
        };
    }
}