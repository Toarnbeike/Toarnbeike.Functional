namespace Toarnbeike.Results.Checks.Evaluators;

public class EqualityEvaluatorTests
{
    private readonly IEvaluator<int> _evaluatorInt = new EqualityEvaluator<int>(5);
    private readonly IEvaluator<string> _evaluatorString = new EqualityEvaluator<string>("test");

    [Test]
    public void Evaluate_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluatorInt.Evaluate(5);
        result.Evaluator.ShouldBe("EqualityEvaluator");
        result.AttemptedValue.ShouldBe(5);
        result.IsInverted.ShouldBeFalse();
        result.EvaluationDetails.ShouldContainKeyAndValue("type", "Int32");
        result.EvaluationDetails.ShouldContainKeyAndValue("expected", 5);
    }

    [Test]
    public void Evaluate_Should_ReturnValid_WhenValuesAreEqualInt()
    {
        var result = _evaluatorInt.Evaluate(5);
        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValuesAreNotEqualInt()
    {
        var result = _evaluatorInt.Evaluate(10);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void Evaluate_Should_ReturnValid_WhenValuesAreEqualString()
    {
        var result = _evaluatorString.Evaluate("test");
        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValuesAreNotEqualString()
    {
        var result = _evaluatorString.Evaluate("not test");
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValuesAreNotEqualString_CaseSensitive()
    {
        var result = _evaluatorString.Evaluate("Test");
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void EvaluateInverted_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluatorInt.Evaluate(5, inverse: true);
        result.IsInverted.ShouldBeTrue();
    }

    [Test]
    public void EvaluateInverted_Should_ReturnInvalid_WhenValuesAreEqualInt()
    {
        var result = _evaluatorInt.Evaluate(5, inverse: true);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void EvaluateInverted_Should_ReturnInvalid_WhenValuesAreEqualString()
    {
        var result = _evaluatorString.Evaluate("test", inverse: true);
        result.IsValid.ShouldBeFalse();
    }
}