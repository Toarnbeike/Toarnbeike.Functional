namespace Toarnbeike.Results.Checks.Evaluators;

public class StringNotWhiteSpaceEvaluatorTests
{
    private readonly IEvaluator<string> _evaluator = new StringNotWhiteSpaceEvaluator();

    [Test]
    public void Evaluate_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluator.Evaluate("test");
        result.Evaluator.ShouldBe("StringNotWhiteSpaceEvaluator");
        result.AttemptedValue.ShouldBe("test");
        result.IsInverted.ShouldBeFalse();
    }

    [Test]
    public void Evaluate_Should_ReturnValid_WhenStringIsNotWhiteSpace()
    {
        var result = _evaluator.Evaluate("test");
        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenStringIsEmpty()
    {
        var result = _evaluator.Evaluate(string.Empty);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenStringIsNull()
    {
        var result = _evaluator.Evaluate(null!);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenStringIsWhiteSpace()
    {
        var result = _evaluator.Evaluate("   ");
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void EvaluateInverted_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluator.Evaluate("test", inverse: true);
        result.IsInverted.ShouldBeTrue();
    }

    [Test]
    public void EvaluateInverted_Should_ReturnInvalid_WhenStringIsNotWhiteSpace()
    {
        var result = _evaluator.Evaluate("test", inverse: true);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void EvaluateInverted_Should_ReturnValid_WhenStringIsEmpty()
    {
        var result = _evaluator.Evaluate(string.Empty, inverse: true);
        result.IsValid.ShouldBeTrue();
    }
}
