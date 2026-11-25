namespace Toarnbeike.Results.Checks.Evaluators;

public class MultipleOfEvaluatorTests
{
    private readonly IEvaluator<int> _evaluator = new MultipleOfEvaluator<int>(3);

    [Test]
    public void Evaluate_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluator.Evaluate(9);
        result.Evaluator.ShouldBe("MultipleOfEvaluator");
        result.AttemptedValue.ShouldBe(9);
        result.IsInverted.ShouldBeFalse();
        result.EvaluationDetails.ShouldContainKeyAndValue("type", "Int32");
        result.EvaluationDetails.ShouldContainKeyAndValue("factor", 3);
    }

    [Test]
    public void Evaluate_Should_ReturnValid_WhenValueIsMultipleOfThree()
    {
        var result = _evaluator.Evaluate(9);
        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValueIsNotMultipleOfThree()
    {
        var result = _evaluator.Evaluate(10);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void EvaluateInverted_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluator.Evaluate(9, inverse: true);
        result.IsInverted.ShouldBeTrue();
    }

    [Test]
    public void EvaluateInverted_Should_ReturnInvalid_WhenValueIsMultipleOfThree()
    {
        var result = _evaluator.Evaluate(9, inverse: true);
        result.IsValid.ShouldBeFalse();
    }
}
