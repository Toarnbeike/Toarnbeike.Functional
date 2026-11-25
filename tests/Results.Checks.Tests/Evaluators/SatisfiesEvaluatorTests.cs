namespace Toarnbeike.Results.Checks.Evaluators;

public class SatisfiesEvaluatorTests
{
    private readonly IEvaluator<int> _evaluatorGreaterThanZero = new SatisfiesEvaluator<int>(x => x > 0);
    private readonly IEvaluator<string> _evaluatorStringNotEmpty = new SatisfiesEvaluator<string>(x => !string.IsNullOrEmpty(x));

    [Test]
    public void Evaluate_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluatorGreaterThanZero.Evaluate(5);
        result.Evaluator.ShouldBe("SatisfiesEvaluator");
        result.AttemptedValue.ShouldBe(5);
        result.IsInverted.ShouldBeFalse();
        result.EvaluationDetails.ShouldContainKeyAndValue("type", "Int32");
    }

    [Test]
    public void Evaluate_Should_ReturnValid_WhenPredicateIsSatisfiedInt()
    {
        var result = _evaluatorGreaterThanZero.Evaluate(5);
        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenPredicateIsNotSatisfiedInt()
    {
        var result = _evaluatorGreaterThanZero.Evaluate(-1);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void Evaluate_Should_ReturnValid_WhenPredicateIsSatisfiedString()
    {
        var result = _evaluatorStringNotEmpty.Evaluate("test");
        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenPredicateIsNotSatisfiedString()
    {
        var result = _evaluatorStringNotEmpty.Evaluate("");
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void EvaluateInverted_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluatorGreaterThanZero.Evaluate(5, inverse: true);
        result.IsInverted.ShouldBeTrue();
    }

    [Test]
    public void EvaluateInverted_Should_ReturnInvalid_WhenPredicateIsSatisfiedInt()
    {
        var result = _evaluatorGreaterThanZero.Evaluate(5, inverse: true);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void EvaluateInverted_Should_ReturnInvalid_WhenPredicateIsSatisfiedString()
    {
        var result = _evaluatorStringNotEmpty.Evaluate("test", inverse: true);
        result.IsValid.ShouldBeFalse();
    }
}
