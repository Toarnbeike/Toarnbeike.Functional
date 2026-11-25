namespace Toarnbeike.Results.Checks;

/// <summary>
/// Failure that indicates that a Domain Guard (using Rules) failed for the provided parameter.
/// </summary>
/// <param name="ParameterName">The name of the parameter that failed the guard.</param>
public sealed record GuardFailure(string ParameterName, string Message) : DomainFailure(Message);