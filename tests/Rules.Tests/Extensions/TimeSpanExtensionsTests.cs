using Toarnbeike.Functional.TestExtensions;

namespace Toarnbeike.Rules.Extensions;

public class TimeSpanExtensionsTests
{
    private readonly TimeSpan _min = TimeSpan.FromMinutes(10);
    private readonly TimeSpan _max = TimeSpan.FromMinutes(20);
    private readonly TimeSpan _tolerance = TimeSpan.FromMinutes(2);
    private readonly string _message = "Custom duration failure";

    [Test]
    public void AtLeast_EnforcesInclusiveLimit()
    {
        Rule.For(_min).AtLeast(_min).ShouldBeSuccess();
        Rule.For(_max).AtLeast(_min).ShouldBeSuccess();
        Rule.For(_min - TimeSpan.FromTicks(1)).AtLeast(_min).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain($"must be at least {_min}");
    }

    [Test]
    public void AtLeast_UsesCustomMessage() =>
        Rule.For(_min).AtLeast(_max, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void AtMost_EnforcesInclusiveLimit()
    {
        Rule.For(_max).AtMost(_max).ShouldBeSuccess();
        Rule.For(_min).AtMost(_max).ShouldBeSuccess();
        Rule.For(_max + TimeSpan.FromTicks(1)).AtMost(_max).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain($"must be at most {_max}");
    }

    [Test]
    public void AtMost_UsesCustomMessage() =>
        Rule.For(_max).AtMost(_min, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void Between_AcceptsBothBoundariesAndInterior()
    {
        Rule.For(_min).Between(_min, _max).ShouldBeSuccess();
        Rule.For(_min + TimeSpan.FromTicks(1)).Between(_min, _max).ShouldBeSuccess();
        Rule.For(_max).Between(_min, _max).ShouldBeSuccess();
    }

    [Test]
    public void Between_RejectsBelowMinimum() =>
        Rule.For(_min - TimeSpan.FromTicks(1)).Between(_min, _max).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain($"must be between {_min} and {_max}");

    [Test]
    public void Between_RejectsAboveMaximum() =>
        Rule.For(_max + TimeSpan.FromTicks(1)).Between(_min, _max).ShouldBeFailureOfType<RuleFailure>();

    [Test]
    public void Between_UsesCustomMessage() =>
        Rule.For(_min - TimeSpan.FromTicks(1)).Between(_min, _max, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void Around_AcceptsExpectedAndBothBoundaries()
    {
        Rule.For(_min).Around(_min, _tolerance).ShouldBeSuccess();
        Rule.For(_min - _tolerance).Around(_min, _tolerance).ShouldBeSuccess();
        Rule.For(_min + _tolerance).Around(_min, _tolerance).ShouldBeSuccess();
    }

    [Test]
    public void Around_RejectsBelowTolerance() =>
        Rule.For(_min - _tolerance - TimeSpan.FromTicks(1)).Around(_min, _tolerance).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain($"must be around {_min} with a tolerance of {_tolerance}");

    [Test]
    public void Around_RejectsAboveTolerance() =>
        Rule.For(_min + _tolerance + TimeSpan.FromTicks(1)).Around(_min, _tolerance).ShouldBeFailureOfType<RuleFailure>();

    [Test]
    public void Around_UsesCustomMessage() =>
        Rule.For(_max).Around(_min, _tolerance, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);
}
