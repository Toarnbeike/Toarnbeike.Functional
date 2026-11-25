namespace Toarnbeike.Results.Checks.TypeRules;

public delegate Result RuleExecutor<TProperty>(TProperty value, RuleDelegate<TProperty> rule, string? message);

public sealed class RuleTarget<TProperty>(
    TProperty value,
    RuleExecutor<TProperty> executor)
{
    public Result Apply(RuleDelegate<TProperty> rule, string? message = null) =>
        executor(value, rule, message);
}