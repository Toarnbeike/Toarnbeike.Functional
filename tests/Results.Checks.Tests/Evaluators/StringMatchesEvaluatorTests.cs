namespace Toarnbeike.Results.Checks.Evaluators;

public class StringMatchesEvaluatorTests
{
    private readonly IEvaluator<string> _evaluator = new StringMatchesEvaluator(@"^\d{3}-\d{2}-\d{4}$");

    [Test]
    public void Evaluate_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluator.Evaluate("123-45-6789");
        result.AttemptedValue.ShouldBe("123-45-6789");
        result.IsInverted.ShouldBeFalse();
        result.EvaluationDetails.ShouldContainKeyAndValue("pattern", @"^\d{3}-\d{2}-\d{4}$");
    }

    [Test]
    public void Evaluate_Should_ReturnValid_WhenValueMatchesPattern()
    {
        var result = _evaluator.Evaluate("123-45-6789");
        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValueDoesNotMatchPattern()
    {
        var result = _evaluator.Evaluate("invalid-value");
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void EvaluateInverted_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluator.Evaluate("123-45-6789", inverse: true);
        result.IsInverted.ShouldBeTrue();
    }

    [Test]
    public void EvaluateInverted_Should_ReturnInvalid_WhenValueMatchesPattern()
    {
        var result = _evaluator.Evaluate("123-45-6789", inverse: true);
        result.IsValid.ShouldBeFalse();
    }
}
