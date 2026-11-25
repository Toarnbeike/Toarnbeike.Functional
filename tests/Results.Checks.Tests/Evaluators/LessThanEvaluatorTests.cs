namespace Toarnbeike.Results.Checks.Evaluators;

public class LessThanEvaluatorTests
{
    private readonly IEvaluator<int> _evaluatorInt = new LessThanEvaluator<int>(10);
    private readonly IEvaluator<TimeSpan> _evaluatorTimeSpan = new LessThanEvaluator<TimeSpan>(TimeSpan.FromSeconds(10));

    [Test]
    public void Evaluate_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluatorInt.Evaluate(5);
        result.Evaluator.ShouldBe("LessThanEvaluator");
        result.AttemptedValue.ShouldBe(5);
        result.IsInverted.ShouldBeFalse();
        result.EvaluationDetails.ShouldContainKeyAndValue("type", "Int32");
        result.EvaluationDetails.ShouldContainKeyAndValue("comparison", 10);
    }

    [Test]
    public void Evaluate_Should_ReturnValid_WhenValueIsLessThanComparison()
    {
        var result = _evaluatorInt.Evaluate(5);
        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValueIsEqualToComparison()
    {
        var result = _evaluatorInt.Evaluate(10);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValueIsGreaterThanComparison()
    {
        var result = _evaluatorInt.Evaluate(15);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void Evaluate_Should_ReturnValid_WhenValueIsLessThanComparison_TimeSpan()
    {
        var result = _evaluatorTimeSpan.Evaluate(TimeSpan.FromSeconds(5));
        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValueIsEqualToComparison_TimeSpan()
    {
        var result = _evaluatorTimeSpan.Evaluate(TimeSpan.FromSeconds(10));
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValueIsGreaterThanComparison_TimeSpan()
    {
        var result = _evaluatorTimeSpan.Evaluate(TimeSpan.FromSeconds(15));
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void EvaluateInverted_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluatorInt.Evaluate(5, inverse: true);
        result.IsInverted.ShouldBeTrue();
    }

    [Test]
    public void EvalutaeInverted_Should_ReturnInvalid_WhenValueIsLessThanComparison()
    {
        var result = _evaluatorInt.Evaluate(5, inverse: true);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void EvaluateInverted_Should_ReturnValid_WhenValueIsEqualToComparison()
    {
        var result = _evaluatorInt.Evaluate(10, inverse: true);
        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void EvaluateInverted_Should_ReturnValid_WhenValueIsGreaterThanComparison()
    {
        var result = _evaluatorInt.Evaluate(15, inverse: true);
        result.IsValid.ShouldBeTrue();
    }
}
