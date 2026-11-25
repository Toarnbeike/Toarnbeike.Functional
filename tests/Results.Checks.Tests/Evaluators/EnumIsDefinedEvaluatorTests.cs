namespace Toarnbeike.Results.Checks.Evaluators;

public class EnumIsDefinedEvaluatorTests
{
    private readonly IEvaluator<DayOfWeek> _evaluator = new EnumIsDefinedEvaluator<DayOfWeek>();

    [Test]
    public void Evaluate_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluator.Evaluate(DayOfWeek.Monday);
        result.Evaluator.ShouldBe("EnumIsDefinedEvaluator");
        result.AttemptedValue.ShouldBe(DayOfWeek.Monday);
        result.IsInverted.ShouldBeFalse();
        result.EvaluationDetails.ShouldContainKeyAndValue("type", "DayOfWeek");
    }

    [Test]
    public void Evaluate_Should_ReturnValid_WhenValueIsDefinedInEnum()
    {
        var result = _evaluator.Evaluate(DayOfWeek.Wednesday);
        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValueIsNotDefinedInEnum()
    {
        var result = _evaluator.Evaluate((DayOfWeek)10);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenValueIsNotDefinedInEnum_NegativeValue()
    {
        var result = _evaluator.Evaluate((DayOfWeek)(-1));
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void EvaluateInverted_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluator.Evaluate(DayOfWeek.Monday, inverse: true);
        result.IsInverted.ShouldBeTrue();
    }

    [Test]
    public void EvaluateInverted_Should_ReturnInvalid_WhenValueIsDefinedInEnum()
    {
        var result = _evaluator.Evaluate(DayOfWeek.Wednesday, inverse: true);
        result.IsValid.ShouldBeFalse();
    }
}
