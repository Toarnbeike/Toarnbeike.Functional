namespace Toarnbeike.Results.Checks.Evaluators;

public class GreaterThanEvaluatorTests
{
    private readonly IEvaluator<int> _evaluatorInt = new GreaterThanEvaluator<int>(5);
    private readonly IEvaluator<TimeSpan> _evaluatorTimeSpan = new GreaterThanEvaluator<TimeSpan>(TimeSpan.FromSeconds(5));

    [Test]
    public void Evaluate_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluatorInt.Evaluate(6);
        result.Evaluator.ShouldBe("GreaterThanEvaluator");
        result.AttemptedValue.ShouldBe(6);
        result.IsInverted.ShouldBeFalse();
        result.EvaluationDetails.ShouldContainKeyAndValue("type", "Int32");
        result.EvaluationDetails.ShouldContainKeyAndValue("comparison", 5);
    }

    [Test]
    public void Evaluate_Should_ReturnValid_WhenValueIsGreaterThanComparison()
    {
        var result = _evaluatorInt.Evaluate(6);
        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValueIsEqualToComparison()
    {
        var result = _evaluatorInt.Evaluate(5);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValueIsLessThanComparison()
    {
        var result = _evaluatorInt.Evaluate(4);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void Evaluate_Should_ReturnValid_WhenValueIsGreaterThanComparison_TimeSpan()
    {
        var result = _evaluatorTimeSpan.Evaluate(TimeSpan.FromSeconds(6));
        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValueIsEqualToComparison_TimeSpan()
    {
        var result = _evaluatorTimeSpan.Evaluate(TimeSpan.FromSeconds(5));
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValueIsLessThanComparison_TimeSpan()
    {
        var result = _evaluatorTimeSpan.Evaluate(TimeSpan.FromSeconds(4));
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void EvaluateInverted_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluatorInt.Evaluate(6, inverse: true);
        result.IsInverted.ShouldBeTrue();
    }

    [Test]
    public void EvaluateInverted_Should_ReturnInvalid_WhenValueIsGreaterThanComparison()
    {
        var result = _evaluatorInt.Evaluate(6, inverse: true);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void EvaluateInverted_Should_ReturnValid_WhenValueIsEqualToComparison()
    {
        var result = _evaluatorInt.Evaluate(5, inverse: true);
        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void EvaluateInverted_Should_ReturnValid_WhenValueIsLessThanComparison()
    {
        var result = _evaluatorInt.Evaluate(4, inverse: true);
        result.IsValid.ShouldBeTrue();
    }
}
