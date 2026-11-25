namespace Toarnbeike.Results.Rules;

public record RuleFailure(string PropertyName, string FailureMessage, int? Index) 
    : DomainFailure($"Rule failed for Property {(Index is null ? PropertyName : $"{PropertyName}[{Index}]")}: {FailureMessage}");
