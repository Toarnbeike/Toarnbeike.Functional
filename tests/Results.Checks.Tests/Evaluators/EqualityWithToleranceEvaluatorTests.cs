namespace Toarnbeike.Results.Checks.Evaluators;

public class EqualityWithToleranceEvaluatorTests
{
    private readonly double _comparison = 10.0;
    private readonly double _tolerance = 0.5;
    private readonly IEvaluator<double> _evaluator;
    private readonly IEvaluator<double> _evaluatorWithZeroTolerance;

    public EqualityWithToleranceEvaluatorTests()
    {
        _evaluator = new EqualityWithToleranceEvaluator<double>(_comparison, _tolerance);
        _evaluatorWithZeroTolerance = new EqualityWithToleranceEvaluator<double>(_comparison, 0.0);
    }

    [Test]
    public void Evaluate_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluator.Evaluate(9.6);
        result.Evaluator.ShouldBe("EqualityWithToleranceEvaluator");
        result.AttemptedValue.ShouldBe(9.6);
        result.IsInverted.ShouldBeFalse();
        result.EvaluationDetails.ShouldContainKeyAndValue("type", "Double");
        result.EvaluationDetails.ShouldContainKeyAndValue("comparison", _comparison);
        result.EvaluationDetails.ShouldContainKeyAndValue("tolerance", _tolerance);
        result.EvaluationDetails.ShouldContainKeyAndValue("lowerBound", _comparison - _tolerance);
        result.EvaluationDetails.ShouldContainKeyAndValue("upperBound", _comparison + _tolerance);
    }

    [Test]
    public void Evaluate_Should_ReturnValid_WhenValueWithinTolerance()
    {
        var result = _evaluator.Evaluate(10.2);
        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Evaluate_Should_ReturnValid_WhenValueEqualToComparison()
    {
        var result = _evaluator.Evaluate(10.0);
        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Evaluate_Should_ReturnValid_WhenValueEqualToComparisonMinusTolerance()
    {
        var result = _evaluator.Evaluate(_comparison - _tolerance);
        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValueLessThanComparisonMinusTolerance()
    {
        var result = _evaluator.Evaluate(_comparison - _tolerance - 0.1);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValueGreaterThanComparisonPlusTolerance()
    {
        var result = _evaluator.Evaluate(_comparison + _tolerance + 0.1);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValueLessThanComparison()
    {
        var result = _evaluatorWithZeroTolerance.Evaluate(9.9);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValueGreaterThanComparison()
    {
        var result = _evaluatorWithZeroTolerance.Evaluate(10.1);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void EvaluateInverted_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluator.Evaluate(9.6, inverse: true);
        result.IsInverted.ShouldBeTrue();
    }

    [Test]
    public void EvaluateInverted_Should_ReturnInvalid_WhenValueEqualToComparisonPlusTolerance()
    {
        var result = _evaluator.Evaluate(_comparison + _tolerance, inverse: true);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void EvaluateInverted_Should_ReturnValid_WhenValueGreaterThanComparisonPlusTolerance()
    {
        var result = _evaluator.Evaluate(_comparison + _tolerance + 0.1, inverse: true);
        result.IsValid.ShouldBeTrue();
    }
}
