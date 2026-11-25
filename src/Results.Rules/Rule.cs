using System.Runtime.CompilerServices;
using Toarnbeike.Options;

namespace Toarnbeike.Results.Rules;

/// <summary>Creates rule targets for values to validate.</summary>
public static class Rule
{
    /// <summary>Creates a rule target from a value selector.</summary>
    /// <typeparam name="TProperty">The type of the selected value.</typeparam>
    /// <param name="selector">The function that selects the value.</param>
    /// <param name="propertyName">The property name used in failures, or inferred from the selector.</param>
    /// <param name="expression">The caller expression used to infer the property name.</param>
    /// <returns>A rule target for the selected value.</returns>
    public static RuleTarget<TProperty, TProperty> For<TProperty>(
        Func<TProperty> selector, 
        string? propertyName = null,
        [CallerArgumentExpression(nameof(selector))] string? expression = null)
        where TProperty : notnull
    {
        ArgumentNullException.ThrowIfNull(selector);

        return new RuleTarget<TProperty, TProperty>(selector, value => [value], propertyName ?? ExtractPropertyNameFromExpression(expression));
    }

    /// <summary>Creates a rule target from a value.</summary>
    /// <typeparam name="TProperty">The type of the value.</typeparam>
    /// <param name="value">The value to validate.</param>
    /// <param name="propertyName">The property name used in failures, or inferred from the value expression.</param>
    /// <param name="expression">The caller expression used to infer the property name.</param>
    /// <returns>A rule target for the value.</returns>
    public static RuleTarget<TProperty, TProperty> For<TProperty>(
        TProperty value, 
        string? propertyName = null, 
        [CallerArgumentExpression(nameof(value))] string? expression = null) 
        where TProperty : notnull
    {
        return For(() => value, propertyName ?? ExtractPropertyNameFromExpression(expression));
    }

    /// <summary>Creates a rule target from a sequence selector.</summary>
    /// <typeparam name="TProperty">The type of each selected value.</typeparam>
    /// <param name="selector">The function that selects the sequence.</param>
    /// <param name="propertyName">The property name used in failures, or inferred from the selector.</param>
    /// <param name="expression">The caller expression used to infer the property name.</param>
    /// <returns>A rule target for the selected values.</returns>
    public static RuleTarget<IEnumerable<TProperty>, TProperty> ForEach<TProperty>(
        Func<IEnumerable<TProperty>> selector,
        string? propertyName = null,
        [CallerArgumentExpression(nameof(selector))] string? expression = null)
        where TProperty : notnull
    {
        ArgumentNullException.ThrowIfNull(selector);
        return new RuleTarget<IEnumerable<TProperty>, TProperty>(selector, values => values, propertyName ?? ExtractPropertyNameFromExpression(expression));
    }

    /// <summary>Creates a rule target from a sequence.</summary>
    /// <typeparam name="TProperty">The type of each value in the sequence.</typeparam>
    /// <param name="values">The values to validate.</param>
    /// <param name="propertyName">The property name used in failures, or inferred from the values expression.</param>
    /// <param name="expression">The caller expression used to infer the property name.</param>
    /// <returns>A rule target for the values.</returns>
    public static RuleTarget<IEnumerable<TProperty>, TProperty> ForEach<TProperty>(
        IEnumerable<TProperty> values,
        string? propertyName = null,
        [CallerArgumentExpression(nameof(values))] string? expression = null)
        where TProperty : notnull
    {
        return ForEach(() => values, propertyName ?? ExtractPropertyNameFromExpression(expression));
    }

    /// <summary>Creates a rule target that includes the selected value only when a condition is true.</summary>
    /// <typeparam name="TProperty">The type of the selected value.</typeparam>
    /// <param name="condition">The condition that controls whether the value is included.</param>
    /// <param name="selector">The function that selects the value.</param>
    /// <param name="propertyName">The property name used in failures, or inferred from the selector.</param>
    /// <param name="expression">The caller expression used to infer the property name.</param>
    /// <returns>A conditional rule target for the selected value.</returns>
    public static RuleTarget<TProperty, TProperty> If<TProperty>(
        Func<bool> condition,
        Func<TProperty> selector,
        string? propertyName = null,
        [CallerArgumentExpression(nameof(selector))] string? expression = null)
        where TProperty : notnull
    {
        ArgumentNullException.ThrowIfNull(condition);
        ArgumentNullException.ThrowIfNull(selector);
        return new RuleTarget<TProperty, TProperty>(selector, value => condition() ? [value] : [], propertyName ?? ExtractPropertyNameFromExpression(expression));
    }

    /// <summary>Creates a rule target that includes the selected value only when a condition is true.</summary>
    /// <typeparam name="TProperty">The type of the selected value.</typeparam>
    /// <param name="condition">The condition that controls whether the value is included.</param>
    /// <param name="value">The value to include if the condition is true.</param>
    /// <param name="propertyName">The property name used in failures, or inferred from the value.</param>
    /// <param name="expression">The caller expression used to infer the property name.</param>
    /// <returns>A conditional rule target for the selected value.</returns>
    public static RuleTarget<TProperty, TProperty> If<TProperty>(
        Func<bool> condition,
        TProperty value,
        string? propertyName = null,
        [CallerArgumentExpression(nameof(value))] string? expression = null)
        where TProperty : notnull
    {
        return If(condition, () => value, propertyName ?? ExtractPropertyNameFromExpression(expression));
    }

    /// <summary>Creates a rule target that expects an option to contain a value.</summary>
    /// <typeparam name="TProperty">The type of the optional value.</typeparam>
    /// <param name="selector">The function that selects the option.</param>
    /// <param name="propertyName">The property name used in failures, or inferred from the selector.</param>
    /// <param name="expression">The caller expression used to infer the property name.</param>
    /// <returns>A rule target for the option's value; a missing value produces a failure.</returns>
    public static RuleTarget<Option<TProperty>, TProperty> ForSome<TProperty>(
        Func<Option<TProperty>> selector,
        string? propertyName = null,
        [CallerArgumentExpression(nameof(selector))] string? expression = null)
        where TProperty : notnull
    {
        ArgumentNullException.ThrowIfNull(selector);
        propertyName ??= ExtractPropertyNameFromExpression(expression);

        return new RuleTarget<Option<TProperty>, TProperty>(selector, option => option switch 
        { 
            TProperty value => [value], 
            None => [] 
        }, propertyName,
        FailureWhenNoEvaluations: new RuleFailure(propertyName, "Expected Some value, received None", null));
    }

    /// <summary>Creates a rule target that expects an option to contain a value.</summary>
    /// <typeparam name="TProperty">The type of the optional value.</typeparam>
    /// <param name="value">The optional value to evaluate.</param>
    /// <param name="propertyName">The property name used in failures, or inferred from the value.</param>
    /// <param name="expression">The caller expression used to infer the property name.</param>
    /// <returns>A rule target for the option's value; a missing value produces a failure.</returns>
    public static RuleTarget<Option<TProperty>, TProperty> ForSome<TProperty>(
        Option<TProperty> value,
        string? propertyName = null,
        [CallerArgumentExpression(nameof(value))] string? expression = null)
        where TProperty : notnull
    {
        return ForSome(() => value, propertyName ?? ExtractPropertyNameFromExpression(expression));
    }

    /// <summary>Creates a rule target that validates an option's value when present.</summary>
    /// <typeparam name="TProperty">The type of the optional value.</typeparam>
    /// <param name="selector">The function that selects the option.</param>
    /// <param name="propertyName">The property name used in failures, or inferred from the selector.</param>
    /// <param name="expression">The caller expression used to infer the property name.</param>
    /// <returns>A rule target that skips validation when the option has no value.</returns>
    public static RuleTarget<Option<TProperty>, TProperty> IfSome<TProperty>(
        Func<Option<TProperty>> selector,
        string? propertyName = null,
        [CallerArgumentExpression(nameof(selector))] string? expression = null)
        where TProperty : notnull
    {
        ArgumentNullException.ThrowIfNull(selector);

        return new RuleTarget<Option<TProperty>, TProperty>(selector, option => option switch 
        { 
            TProperty value => [value], 
            None => [] 
        }, propertyName ??= ExtractPropertyNameFromExpression(expression));
    }

    /// <summary>Creates a rule target that validates an option's value when present.</summary>
    /// <typeparam name="TProperty">The type of the optional value.</typeparam>
    /// <param name="value">The optional value to evaluate.</param>
    /// <param name="propertyName">The property name used in failures, or inferred from the value.</param>
    /// <param name="expression">The caller expression used to infer the property name.</param>
    /// <returns>A rule target that skips validation when the option has no value.</returns>
    public static RuleTarget<Option<TProperty>, TProperty> IfSome<TProperty>(
        Option<TProperty> value,
        string? propertyName = null,
        [CallerArgumentExpression(nameof(value))] string? expression = null)
        where TProperty : notnull
    {
        return IfSome(() => value, propertyName ?? ExtractPropertyNameFromExpression(expression));
    }

    /// <summary>Extracts a property name from a caller expression.</summary>
    /// <param name="expression">The expression to parse.</param>
    /// <returns>The property expression extracted from the caller expression.</returns>
    private static string ExtractPropertyNameFromExpression(string? expression)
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
