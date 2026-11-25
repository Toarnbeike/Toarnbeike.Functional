namespace Toarnbeike.Results.Checks.Evaluators;

public class EnumIsOneOfEvaluatorTests
{
    private readonly IEvaluator<DayOfWeek> _evaluator = new EnumIsOneOfEvaluator<DayOfWeek>([DayOfWeek.Saturday, DayOfWeek.Sunday]);

    [Test]
    public void Evaluate_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluator.Evaluate(DayOfWeek.Monday);
        result.Evaluator.ShouldBe("EnumIsOneOfEvaluator");
        result.AttemptedValue.ShouldBe(DayOfWeek.Monday);
        result.IsInverted.ShouldBeFalse();
        result.EvaluationDetails.ShouldContainKeyAndValue("type", "DayOfWeek");
    }

    [Test]
    public void Evaluate_Should_ReturnValid_WhenValueIsInDefinedSet()
    {
        var result = _evaluator.Evaluate(DayOfWeek.Sunday);
        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValueIsNotInDefinedSet()
    {
        var result = _evaluator.Evaluate(DayOfWeek.Monday);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValueIsNotDefined()
    {
        var result = _evaluator.Evaluate((DayOfWeek)(10));
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void EvaluateInverted_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluator.Evaluate(DayOfWeek.Monday, inverse: true);
        result.IsInverted.ShouldBeTrue();
    }

    [Test]
    public void EvaluateInverted_Should_ReturnInvalid_WhenValueIsInDefinedSet()
    {
        var result = _evaluator.Evaluate(DayOfWeek.Sunday, inverse: true);
        result.IsValid.ShouldBeFalse();
    }
}