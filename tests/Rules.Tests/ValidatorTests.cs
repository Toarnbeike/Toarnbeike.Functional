using Toarnbeike.Functional.TestExtensions;
using Toarnbeike.Options;
using Toarnbeike.Results;
using Toarnbeike.Rules.Extensions;

namespace Toarnbeike.Rules;

public class ValidatorTests
{
    private readonly IValidator<TestDto> _validator = new TestDtoValidator();

    [Test]
    public void Validate_ShouldReturnSuccess_WhenAllRulesPass()
    {
        var dto = TestDto.CreateValid();
        var result = _validator.Validate(dto);
        result.ShouldBeSuccess();
    }

    [Test]
    public void Validate_Should_ReturnValidationFailure_WhenSingleRuleFails()
    {
        var dto = TestDto.CreateValid() with { Value1 = string.Empty };
        var result = _validator.Validate(dto);
        var failure = result.ShouldBeFailureOfType<ValidationFailure>();
        failure.Property.ShouldBe("Value1");
        failure.ValidationMessage.ShouldBe("Custom message");
    }

    [Test]
    public void Validate_Should_ReturnValidationFailureSummary_WhenMultipleRulesFail()
    {
        var dto = TestDto.CreateValid() with { Value1 = string.Empty, Value2 = string.Empty };
        var result = _validator.Validate(dto);
        var failureSummary = result.ShouldBeFailureOfType<ValidationFailureSummary>();
        failureSummary.GetFailuresFor("Value1").Single().ShouldBe("Custom message");
        failureSummary.GetFailuresFor("optionalValue2").Single().ShouldBe("optionalValue2 cannot be null or empty");
    }

    [Test]
    public void Validate_Should_ReturnValidationFailureSummary_WhenMultipleItemsInEnumerationFail()
    {
        var dto = TestDto.CreateValid() with { Value3 = new List<string> { "Valid1", "", "Valid3", "" } };
        var result = _validator.Validate(dto);
        var failureSummary = result.ShouldBeFailureOfType<ValidationFailureSummary>();
        failureSummary.GetFailuresFor("Value3[1]").Single().ShouldBe("Value3 cannot be null or empty");
        failureSummary.GetFailuresFor("Value3[3]").Single().ShouldBe("Value3 cannot be null or empty");
    }

    [Test]
    public void Validate_Should_ReturnValidationFailure_WhenConditionalRuleFails()
    {
        var dto = TestDto.CreateValid() with { Value4 = string.Empty };
        var result = _validator.Validate(dto);
        var failure = result.ShouldBeFailureOfType<ValidationFailure>();
        failure.Property.ShouldBe("Value4");
        failure.ValidationMessage.ShouldBe("Value4 cannot be null or empty");
    }
}

internal sealed record TestDto(
    string Value1,
    Option<string> Value2,
    IEnumerable<string> Value3,
    string Value4)
{
    public static TestDto CreateValid() => new("ValidValue", Option.Some("SomeValue"), ["Value1", "Value2"], "OptionalValue4");
}

internal sealed class TestDtoValidator : Validator<TestDto>
{
    protected override void RegisterRules(RuleCollection<TestDto> rules)
    {
        rules.Add(dto => Rule.For(dto.Value1).NotEmpty("Custom message"));
        rules.Add(dto => Rule.ForSome(dto.Value2, "optionalValue2").NotEmpty());
        rules.Add(dto => Rule.ForEach(dto.Value3).NotEmpty());
        rules.Add(dto => Rule.If(() => dto.Value3.Count() >= 2, dto.Value4).NotEmpty());
    }
}