using System.Runtime.CompilerServices;
using Toarnbeike.Results.Checks.TypeRules;
using Toarnbeike.Results.Extensions;

namespace Toarnbeike.Results.Checks;

public static class EnsureResultExtensions
{
    extension(Result)
    {
        public static RuleTarget<TProperty> Ensure<TProperty>(
            TProperty property, 
            string? propertyName = null,
            [CallerArgumentExpression(nameof(property))] string? expression = null)
        {
            propertyName ??= ExpressionHelpers.ExtractPropertyName(expression);
            return RuleTargetFactory.Create(property, propertyName,
                static (name, message) => new GuardFailure(name, message));
        }

        public static RuleTarget<IEnumerable<TProperty>> EnsureEach<TProperty>(
            IEnumerable<TProperty> collection,
            string? propertyName = null,
            [CallerArgumentExpression(nameof(collection))] string? expression = null)
        {
            for (int i = 0; i < collection.Count(); i++)
            {

            }
            propertyName ??= ExpressionHelpers.ExtractPropertyName(expression);
            return RuleTargetFactory.Create(collection, propertyName,
                static (name, message) => new GuardFailure(name, message));
        }
    }
}

internal static class RuleTargetFactory
{
    internal static RuleTarget<TProperty> Create<TProperty>(
        TProperty value,
        string propertyName,
        Func<string, string, Failure> failureFactory)
    {
        ArgumentNullException.ThrowIfNull(failureFactory);

        var executor = new RuleExecutor<TProperty>((value, rule, message) =>
        {
            var ruleResult = rule(value);
            return ruleResult.IsValid
                ? Result.Success()
                : Result.Failure(failureFactory(ruleResult.GetPropertyName(propertyName), message ?? ruleResult.Message));
        });

        return new RuleTarget<TProperty>(value, executor);
    }
}

public static class ExpressionHelpers
{
    public static string ExtractPropertyName(string? expression)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(expression);

        var dotIndex = expression.IndexOf('.');

        // get the complete expression after the first dot, e.g., "x => x.Property.SubProperty" -> "Property.SubProperty"
        if (dotIndex >= 0 && dotIndex != expression.Length - 1)
        {
            expression = expression[(dotIndex + 1)..];
        }

        var lamdbaIndex = expression.IndexOf("=>", StringComparison.Ordinal);

        // get the complete expression after the lambda operator, e.g., "value => value" -> "value"
        return lamdbaIndex >= 0 && lamdbaIndex != expression.Length - 1
            ? expression[(lamdbaIndex + 2)..].Trim()
            : expression;
    }
}