using Toarnbeike.Functional.TestExtensions;

namespace Toarnbeike.Rules.Extensions;

public class EnumExtensionsTests
{
    private readonly DayOfWeek _valid = DayOfWeek.Monday;
    private readonly DayOfWeek _other = DayOfWeek.Tuesday;
    private readonly DayOfWeek _undefined = (DayOfWeek)99;
    private readonly DayOfWeek[] _allowed = [DayOfWeek.Monday, DayOfWeek.Wednesday];
    private readonly string _message = "Custom enum failure";

    [Test]
    public void IsDefined_RejectsUndefinedValues()
    {
        Rule.For(_valid).IsDefined().ShouldBeSuccess();
        Rule.For(_undefined).IsDefined().ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must be a defined value of the enum DayOfWeek");
    }

    [Test]
    public void IsDefined_UsesCustomMessage() =>
        Rule.For(_undefined).IsDefined(_message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void OneOf_RequiresAnAllowedValue()
    {
        Rule.For(_valid).OneOf(_allowed).ShouldBeSuccess();
        Rule.For(_other).OneOf(_allowed).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must be one of the specified valid values: Monday, Wednesday");
        Rule.For(_valid).OneOf([]).ShouldBeFailureOfType<RuleFailure>();
    }

    [Test]
    public void OneOf_UsesCustomMessage() =>
        Rule.For(_other).OneOf(_allowed, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void NotOneOf_RejectsDisallowedValues()
    {
        Rule.For(_other).NotOneOf(_allowed).ShouldBeSuccess();
        Rule.For(_valid).NotOneOf(_allowed).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must not be one of the specified invalid values: Monday, Wednesday");
        Rule.For(_valid).NotOneOf([]).ShouldBeSuccess();
    }

    [Test]
    public void NotOneOf_UsesCustomMessage() =>
        Rule.For(_valid).NotOneOf(_allowed, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);
}
