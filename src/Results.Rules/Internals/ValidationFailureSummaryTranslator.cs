namespace Toarnbeike.Results.Rules.Internals;

internal static class ValidationFailureSummaryTranslator
{
    public static Failure CreateValidationFailureSummary(IEnumerable<Failure> failures, string propertyName)
    {
        var aggregation = new List<ValidationFailure>();
        var unconvertableFailure = failures.FirstOrDefault(failure => !CanConvertFailure(failure, aggregation));
        return unconvertableFailure is null
            ? ValidationFailureSummary.Create(aggregation, propertyName)
            : unconvertableFailure;
    }

    private static bool CanConvertFailure(Failure failure, List<ValidationFailure> aggregation)
    {
        return failure switch
        {
            ValidationFailureSummary validationSummary => HandleValidationFailureSummary(validationSummary, aggregation), // This one first, because it implements ValidationFailure.
            ValidationFailure validation => HandleValidationFailure(validation, aggregation),
            RuleFailure rule => HandleRuleFailure(rule, aggregation),
            AggregateFailure aggregate => HandleAggregateFailure(aggregate, aggregation),
            _ => false
        };
    }

    private static bool HandleValidationFailure(ValidationFailure failure, List<ValidationFailure> aggregation)
    {
        aggregation.Add(failure);
        return true;
    }

    private static bool HandleRuleFailure(RuleFailure failure, List<ValidationFailure> aggregation)
    {
        var propertyName = failure.Index is null ? failure.PropertyName : $"{failure.PropertyName}[{failure.Index}]";
        aggregation.Add(new ValidationFailure(propertyName, failure.FailureMessage));
        return true;
    }

    private static bool HandleAggregateFailure(AggregateFailure failure, List<ValidationFailure> aggregation)
    {
        return failure.Failures.All(innerFailure => CanConvertFailure(innerFailure, aggregation));  // Recursively handle inner failures, and return true only if all inner failures can be converted.
    }

    private static bool HandleValidationFailureSummary(ValidationFailureSummary failure, List<ValidationFailure> aggregation)
    {
        aggregation.AddRange(failure.Failures.SelectMany(kvp => kvp.Value.Select(message => new ValidationFailure(kvp.Key, message))));
        return true;
    }
}
