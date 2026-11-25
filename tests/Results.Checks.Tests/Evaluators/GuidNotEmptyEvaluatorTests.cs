namespace Toarnbeike.Results.Checks.Evaluators;

public class GuidNotEmptyEvaluatorTests
{
    private readonly IEvaluator<Guid> _evaluator = new GuidNotEmptyEvaluator();
    [Test]
    public void Evaluate_Should_PopulateDetailsCorrectly()
    {
        var value = Guid.NewGuid();
        var result = _evaluator.Evaluate(value);
        result.Evaluator.ShouldBe("GuidNotEmptyEvaluator");
        result.AttemptedValue.ShouldBe(value);
        result.IsInverted.ShouldBeFalse();
    }

    [Test]
    public void Evaluate_Should_ReturnValid_WhenGuidIsNotEmpty()
    {
        var result = _evaluator.Evaluate(Guid.NewGuid());
        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Evaluate_Should_ReturnValid_WhenGuidIsVersion7()
    {
        var result = _evaluator.Evaluate(Guid.CreateVersion7());
        result.IsValid.ShouldBeTrue();
    }

    [Test]
    public void Evaluate_Should_ReturnInvalid_WhenGuidIsEmpty()
    {
        var result = _evaluator.Evaluate(Guid.Empty);
        result.IsValid.ShouldBeFalse();
    }

    [Test]
    public void EvaluateInverted_Should_PopulateDetailsCorrectly()
    {
        var result = _evaluator.Evaluate(Guid.NewGuid(), inverse: true);
        result.IsInverted.ShouldBeTrue();
    }

    [Test]
    public void EvaluateInverted_Should_ReturnInvalid_WhenGuidIsNotEmpty()
    {
        var result = _evaluator.Evaluate(Guid.NewGuid(), inverse: true);
        result.IsValid.ShouldBeFalse();
    }
}
