using Toarnbeike.Functional.TestExtensions;

namespace Toarnbeike.Rules.Extensions;

public class StringExtensionsTests
{
    private readonly string _empty = string.Empty;
    private readonly string _whitespace = " \t";
    private readonly string _value = "abc";
    private readonly string _message = "Custom string failure";
    private readonly string _pattern = "^[a-z]+$";

    [Test]
    public void NotEmpty_RejectsNullAndEmptyButAcceptsWhitespace()
    {
        Rule.For(_value).NotEmpty().ShouldBeSuccess();
        Rule.For(_whitespace).NotEmpty().ShouldBeSuccess();
        Rule.For(_empty).NotEmpty().ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("cannot be null or empty");
        Rule.For(value: (string)null!).NotEmpty().ShouldBeFailureOfType<RuleFailure>();
    }

    [Test]
    public void NotEmpty_UsesCustomMessage() =>
        Rule.For(_empty).NotEmpty(_message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void NotWhitespace_RejectsNullEmptyAndWhitespace()
    {
        Rule.For(_value).NotWhitespace().ShouldBeSuccess();
        Rule.For(_whitespace).NotWhitespace().ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("cannot be null or whitespace");
        Rule.For(_empty).NotWhitespace().ShouldBeFailureOfType<RuleFailure>();
        Rule.For(value: (string)null!).NotWhitespace().ShouldBeFailureOfType<RuleFailure>();
    }

    [Test]
    public void NotWhitespace_UsesCustomMessage() =>
        Rule.For(_whitespace).NotWhitespace(_message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void MinLength_EnforcesInclusiveLimit()
    {
        Rule.For(_value).MinLength(3).ShouldBeSuccess();
        Rule.For(_value).MinLength(2).ShouldBeSuccess();
        Rule.For(_value).MinLength(4).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must be at least 4 characters long");
    }

    [Test]
    public void MinLength_UsesCustomMessage() =>
        Rule.For(_value).MinLength(4, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void MaxLength_EnforcesInclusiveLimit()
    {
        Rule.For(_value).MaxLength(3).ShouldBeSuccess();
        Rule.For(_value).MaxLength(4).ShouldBeSuccess();
        Rule.For(_value).MaxLength(2).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must be at most 2 characters long");
    }

    [Test]
    public void MaxLength_UsesCustomMessage() =>
        Rule.For(_value).MaxLength(2, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void LengthBetween_AcceptsBothBoundariesAndInterior()
    {
        Rule.For(_value).LengthBetween(3, 5).ShouldBeSuccess();
        Rule.For(_value).LengthBetween(2, 4).ShouldBeSuccess();
        Rule.For(_value).LengthBetween(1, 3).ShouldBeSuccess();
    }

    [Test]
    public void LengthBetween_RejectsBelowMinimum() =>
        Rule.For(_value).LengthBetween(4, 5).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must be between 4 and 5 characters long");

    [Test]
    public void LengthBetween_RejectsAboveMaximum() =>
        Rule.For(_value).LengthBetween(1, 2).ShouldBeFailureOfType<RuleFailure>();

    [Test]
    public void LengthBetween_UsesCustomMessage() =>
        Rule.For(_value).LengthBetween(4, 5, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void MatchesRegex_RequiresMatch()
    {
        Rule.For(_value).MatchesRegex(_pattern).ShouldBeSuccess();
        Rule.For(_whitespace).MatchesRegex(_pattern).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain($"must match the regex pattern '{_pattern}'");
    }

    [Test]
    public void MatchesRegex_UsesCustomMessage() =>
        Rule.For(_empty).MatchesRegex(_pattern, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void MatchesRegex_InvalidPatternThrows() =>
        Should.Throw<ArgumentException>(() => Rule.For(_value).MatchesRegex("["));
}
