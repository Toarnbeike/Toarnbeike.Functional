using Toarnbeike.Functional.TestExtensions;
using Toarnbeike.Options;
using Toarnbeike.Results;
using Toarnbeike.Rules.Extensions;

namespace Toarnbeike.Rules;

public class RuleTests
{
    private readonly string _valid = "success";
    private readonly string _invalid = string.Empty;
    
    [Test]
    public void For_Should_ReturnSuccess_When_RulePasses()
    {
        var result = Rule.For(_valid).NotEmpty();
        result.IsSuccess.ShouldBeTrue();
    }

    [Test]
    public void For_Should_ReturnFailure_When_RuleFails()
    {
        var result = Rule.For(_invalid).NotEmpty();
        result.IsFailure.ShouldBeTrue();
    }

    [Test]
    public void For_Should_ReturnFailureWithCustomPropertyName_When_RuleFails()
    {
        var customPropertyName = "CustomProperty";
        var result = Rule.For(_invalid, customPropertyName).NotEmpty();
        var failure = result.ShouldBeFailureOfType<RuleFailure>();
        failure.PropertyName.ShouldBe(customPropertyName);
    }

    [Test]
    public void For_Should_ReturnFailureWithCustomMessage_When_RuleFails()
    {
        var customMessage = "Custom failure message";
        var result = Rule.For(_invalid).NotEmpty(customMessage);
        var failure = result.ShouldBeFailureOfType<RuleFailure>();
        failure.Message.ShouldBe("Rule failed for Property _invalid: Custom failure message");
    }

    [Test]
    public void For_Should_ReturnSuccces_When_RulePasses_WithPropertySelector()
    {
        var result = Rule.For(() => _valid).NotEmpty();
        result.IsSuccess.ShouldBeTrue();
    }

    [Test]
    public void For_Should_ReturnFailure_When_RuleFails_WithPropertySelector()
    {
        var result = Rule.For(() => _invalid).NotEmpty();
        result.IsFailure.ShouldBeTrue();
    }

    [Test]
    public void For_Should_ReturnFailureWithCustomPropertyName_When_RuleFails_WithPropertySelector()
    {
        var customPropertyName = "CustomProperty";
        var result = Rule.For(() => _invalid, customPropertyName).NotEmpty();
        var failure = result.ShouldBeFailureOfType<RuleFailure>();
        failure.PropertyName.ShouldBe(customPropertyName);
    }

    [Test]
    public void For_Should_ReturnFailureWithCustomMessage_When_RuleFails_WithPropertySelector()
    {
        var customMessage = "Custom failure message";
        var result = Rule.For(() => _invalid).NotEmpty(customMessage);
        var failure = result.ShouldBeFailureOfType<RuleFailure>();
        failure.Message.ShouldBe("Rule failed for Property _invalid: Custom failure message");
    }

    [Test]
    public void ForEach_Should_ReturnSuccess_When_AllRulesPass()
    {
        var values = new List<string> { "value1", "value2", "value3" };
        var result = Rule.ForEach(values).NotEmpty();
        result.IsSuccess.ShouldBeTrue();
    }

    [Test]
    public void ForEach_Should_ReturnFailure_When_SingleRuleFails_WithRuleFailure()
    {
        var values = new List<string> { "value1", string.Empty, "value3" };
        var result = Rule.ForEach(values).NotEmpty();
        var failure = result.ShouldBeFailureOfType<RuleFailure>();
        failure.PropertyName.ShouldBe("values");
        failure.Index.ShouldBe(1);
        failure.Message.ShouldBe("Rule failed for Property values[1]: values cannot be null or empty");
    }

    [Test]
    public void ForEach_Should_ReturnAggregateFailure_When_MultipleRulesFail()
    {
        var values = new List<string> { string.Empty, "value2", string.Empty };
        var result = Rule.ForEach(values).NotEmpty();
        var aggregateFailure = result.ShouldBeFailureOfType<AggregateFailure>();
        aggregateFailure.Failures.Count().ShouldBe(2);

        var failure1 = aggregateFailure.Failures.First() as RuleFailure;
        failure1.ShouldNotBeNull();
        failure1.PropertyName.ShouldBe("values");
        failure1.Index.ShouldBe(0);
        failure1.Message.ShouldBe("Rule failed for Property values[0]: values cannot be null or empty");
        var failure2 = aggregateFailure.Failures.Last() as RuleFailure;
        failure2.ShouldNotBeNull();
        failure2.PropertyName.ShouldBe("values");
        failure2.Index.ShouldBe(2);
        failure2.Message.ShouldBe("Rule failed for Property values[2]: values cannot be null or empty");
    }

    [Test]
    public void ForEach_Should_ReturnFailureWithCustomPropertyName_When_RuleFails()
    {
        var values = new List<string> { "value1", string.Empty, "value3" };
        var customPropertyName = "CustomCollection";
        var result = Rule.ForEach(values, customPropertyName).NotEmpty();
        var failure = result.ShouldBeFailureOfType<RuleFailure>();
        failure.PropertyName.ShouldBe(customPropertyName);
        failure.Index.ShouldBe(1);
    }

    [Test]
    public void ForEach_Should_ReturnFailureWithCustomMessage_When_RuleFails()
    {
        var values = new List<string> { "value1", string.Empty, "value3" };
        var customMessage = "Custom failure message";
        var result = Rule.ForEach(values).NotEmpty(customMessage);
        var failure = result.ShouldBeFailureOfType<RuleFailure>();
        failure.Message.ShouldBe("Rule failed for Property values[1]: Custom failure message");
    }

    [Test]
    public void ForEach_Should_ReturnSuccess_WhenCollectionIsEmpty()
    {
        var values = new List<string>();
        var result = Rule.ForEach(values).NotEmpty();
        result.IsSuccess.ShouldBeTrue();
    }

    [Test]
    public void If_Should_ReturnSuccess_When_ConditionIsFalse()
    {
        var result = Rule.If(() => false, () => _invalid).NotEmpty();
        result.IsSuccess.ShouldBeTrue();
    }

    [Test]
    public void If_Should_ReturnSuccess_When_ConditionIsTrueAndRulePasses()
    {
        var result = Rule.If(() => true, () => _valid).NotEmpty();
        result.IsSuccess.ShouldBeTrue();
    }

    [Test]
    public void If_Should_ReturnFailure_When_ConditionIsTrueAndRuleFails()
    {
        var result = Rule.If(() => true, () => _invalid).NotEmpty();
        result.IsFailure.ShouldBeTrue();
    }

    [Test]
    public void If_Should_ReturnFailureWithCustomPropertyName_When_ConditionIsTrueAndRuleFails()
    {
        var customPropertyName = "CustomProperty";
        var result = Rule.If(() => true, () => _invalid, customPropertyName).NotEmpty();
        var failure = result.ShouldBeFailureOfType<RuleFailure>();
        failure.PropertyName.ShouldBe(customPropertyName);
    }

    [Test]
    public void If_Should_ReturnFailureWithCustomMessage_When_ConditionIsTrueAndRuleFails()
    {
        var customMessage = "Custom failure message";
        var result = Rule.If(() => true, () => _invalid).NotEmpty(customMessage);
        var failure = result.ShouldBeFailureOfType<RuleFailure>();
        failure.Message.ShouldBe("Rule failed for Property _invalid: Custom failure message");
    }

    [Test]
    public void If_Should_NotExecuteRule_When_ConditionIsFalse()
    {
        var result = Rule.If(() => false, () => _valid).ShouldNotBeCalled();
        result.IsSuccess.ShouldBeTrue();
    }

    [Test]
    public void ForSome_Should_ReturnFailure_WhenOptionIsNone()
    {
        var option = Option<string>.None;
        var result = Rule.ForSome(() => option).NotEmpty();
        var failure = result.ShouldBeFailureOfType<RuleFailure>();
        failure.FailureMessage.ShouldBe("Expected Some value, received None");
    }

    [Test]
    public void ForSome_Should_ReturnSuccess_WhenOptionIsValidSome()
    {
        var option = Option<string>.Some(_valid);
        var result = Rule.ForSome(() => option).NotEmpty();
        result.IsSuccess.ShouldBeTrue();
    }

    [Test]
    public void ForSome_Should_ReturnFailure_WhenOptionIsInvalidSome()
    {
        var option = Option<string>.Some(_invalid);
        var result = Rule.ForSome(() => option).NotEmpty();
        result.IsFailure.ShouldBeTrue();
    }

    [Test]
    public void ForSome_Should_ReturnFailureWithCustomPropertyName_When_OptionIsNone()
    {
        var option = Option<string>.None;
        var customPropertyName = "CustomOption";
        var result = Rule.ForSome(() => option, customPropertyName).NotEmpty();
        var failure = result.ShouldBeFailureOfType<RuleFailure>();
        failure.PropertyName.ShouldBe(customPropertyName);
    }

    [Test]
    public void ForSome_Should_ReturnFailureWithCustomPropertyName_When_OptionIsInvalidSome()
    {
        var option = Option<string>.Some(_invalid);
        var customPropertyName = "CustomOption";
        var result = Rule.ForSome(() => option, customPropertyName).NotEmpty();
        var failure = result.ShouldBeFailureOfType<RuleFailure>();
        failure.PropertyName.ShouldBe(customPropertyName);
    }

    [Test]
    public void ForSome_Should_ReturnFailureWithNoneFailureMessage_When_CustomMessageIsProvided_And_OptionIsNone()
    {
        var option = Option<string>.None;
        var customMessage = "Custom failure message";
        var result = Rule.ForSome(() => option).NotEmpty(customMessage);
        var failure = result.ShouldBeFailureOfType<RuleFailure>();
        failure.Message.ShouldBe("Rule failed for Property option: Expected Some value, received None");
    }

    [Test]
    public void ForSome_Should_ReturnFailureWithCustomMessage_When_OptionIsInvalidSome()
    {
        var option = Option<string>.Some(_invalid);
        var customMessage = "Custom failure message";
        var result = Rule.ForSome(() => option).NotEmpty(customMessage);
        var failure = result.ShouldBeFailureOfType<RuleFailure>();
        failure.Message.ShouldBe("Rule failed for Property option: Custom failure message");
    }

    [Test]
    public void IfSome_Should_ReturnSuccess_WhenOptionIsNone()
    {
        var option = Option<string>.None;
        var result = Rule.IfSome(() => option).ShouldNotBeCalled();
        result.IsSuccess.ShouldBeTrue();
    }

    [Test]
    public void IsSome_Should_ReturnSuccess_WhenOptionIsValidSome()
    {
        var option = Option<string>.Some(_valid);
        var result = Rule.IfSome(() => option).NotEmpty();
        result.IsSuccess.ShouldBeTrue();
    }

    [Test]
    public void IsSome_Should_ReturnFailure_WhenOptionIsInvalidSome()
    {
        var option = Option<string>.Some(_invalid);
        var result = Rule.IfSome(() => option).NotEmpty();
        result.IsFailure.ShouldBeTrue();
    }

    [Test]
    public void IsSome_Should_ReturnFailureWithCustomPropertyName_When_OptionIsInvalidSome()
    {
        var option = Option<string>.Some(_invalid);
        var customPropertyName = "CustomOption";
        var result = Rule.IfSome(() => option, customPropertyName).NotEmpty();
        var failure = result.ShouldBeFailureOfType<RuleFailure>();
        failure.PropertyName.ShouldBe(customPropertyName);
    }

    [Test]
    public void IsSome_Should_ReturnFailureWithCustomMessage_When_OptionIsInvalidSome()
    {
        var option = Option<string>.Some(_invalid);
        var customMessage = "Custom failure message";
        var result = Rule.IfSome(() => option).NotEmpty(customMessage);
        var failure = result.ShouldBeFailureOfType<RuleFailure>();
        failure.Message.ShouldBe("Rule failed for Property option: Custom failure message");
    }
}

internal static class ThrowingTypeRule
{
    public static Result<T> ShouldNotBeCalled<T, TOther>(this RuleTarget<T, TOther> ruleTarget) where T : notnull
    {
        return ruleTarget.Apply((value, propertyName) => throw new InvalidOperationException("Should not be called"));
    }
}