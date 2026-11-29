using Toarnbeike.Functional.TestExtensions;

namespace Toarnbeike.Rules.Extensions;

public class ObjectExtensionsTests
{
    private readonly Sample _value = new(1);
    private readonly Sample _equal = new(1);
    private readonly Sample _different = new(2);
    private readonly string _message = "Custom object failure";

    [Test]
    public void Equal_UsesDefaultEquality()
    {
        Rule.For(_value).Equal(_equal).ShouldBeSuccess();
        Rule.For(_value).Equal(_different).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must be equal to the specified object");
    }

    [Test]
    public void Equal_UsesCustomMessage() =>
        Rule.For(_value).Equal(_different, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void NotEqual_UsesDefaultEquality()
    {
        Rule.For(_value).NotEqual(_different).ShouldBeSuccess();
        Rule.For(_value).NotEqual(_equal).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must not be equal to the specified object");
    }

    [Test]
    public void NotEqual_UsesCustomMessage() =>
        Rule.For(_value).NotEqual(_equal, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void Must_RequiresPredicateToPass()
    {
        Rule.For(_value).Must(value => value.Number == 1, _message).ShouldBeSuccess();
        Rule.For(_value).Must(value => value.Number == 2, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);
    }

    [Test]
    public void MustNot_RequiresPredicateToFail()
    {
        Rule.For(_value).MustNot(value => value.Number == 2, _message).ShouldBeSuccess();
        Rule.For(_value).MustNot(value => value.Number == 1, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);
    }

    private sealed record Sample(int Number);
}
