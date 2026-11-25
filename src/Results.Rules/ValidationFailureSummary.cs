namespace Toarnbeike.Results.Rules;

/// <summary>
/// Represents a validation failure that combines multiple <see cref="ValidationFailure"/> instances
/// into a single <see cref="Failure"/>.
/// </summary>
/// <remarks>
/// Stores validation messages grouped by property name. 
/// Use <see cref="Failures"/> to retrieve all grouped failures, or <see cref="GetFailuresFor(string)"/> to retrieve messages for a specific property.
/// </remarks>
public sealed record ValidationFailureSummary : ValidationFailure
{
    /// <summary>
    /// Gets all validation failures grouped by property name.
    /// </summary>
    public IDictionary<string, string[]> Failures { get; }

    /// <summary>
    /// Create a single ValidationFailure or a ValidationFailureSummary depending on the amount of <paramref name="failures"/>
    /// </summary>
    /// <param name="failures">The failure(s) that initialize this summary.</param>
    /// <param name="propertyName">The name of the base property for which the failures are collected.</param>
    /// <param name="message">Optionally a message for the root failure. Defaults to "Multiple validation failures occurred."</param>
    /// <returns>Either a single <see cref="ValidationFailure"/> if there is only one failure, or a summary when there are multiple failures.</returns>
    /// <exception cref="ArgumentException">Thrown if the Create method is called without actual failures.</exception>
    public static ValidationFailure Create(ICollection<ValidationFailure> failures, string propertyName, string? message = null) =>
        failures.Count switch
        {
            0 => throw new ArgumentException("At least one failure is required.", nameof(failures)),
            1 => failures.Single(),
            _ => new ValidationFailureSummary(failures, propertyName, message ?? "Multiple validation failures occurred.")
        };
    
    /// <summary>
    /// Gets all validation messages for the specified <paramref name="propertyName"/>.
    /// </summary>
    /// <param name="propertyName">The name of the property.</param>
    /// <returns>A collection of messages, or an empty collection if none exist.</returns>
    public IEnumerable<string> GetFailuresFor(string propertyName)
    {
        return Failures.TryGetValue(propertyName, out var messages)
            ? messages
            : Enumerable.Empty<string>();
    }

    private ValidationFailureSummary(ICollection<ValidationFailure> failures, string propertyName, string message)
    : base(propertyName, message)
    {
        Failures = failures
            .GroupBy(f => f.Property)
            .ToDictionary(g => g.Key, g => g.Select(f => f.ValidationMessage).ToArray());
    }
}
