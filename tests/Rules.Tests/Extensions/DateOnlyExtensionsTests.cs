using Toarnbeike.Functional.TestExtensions;

namespace Toarnbeike.Rules.Extensions;

public class DateOnlyExtensionsTests
{
    private readonly DateOnly _start = new(2024, 1, 10);
    private readonly DateOnly _end = new(2024, 1, 20);
    private readonly string _message = "Custom date failure";

    [Test]
    public void OnOrBefore_EnforcesInclusiveLimit()
    {
        Rule.For(_start.AddDays(-1)).OnOrBefore(_start).ShouldBeSuccess();
        Rule.For(_start).OnOrBefore(_start).ShouldBeSuccess();
        Rule.For(_start.AddDays(1)).OnOrBefore(_start).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain($"must be on or before {_start}");
    }

    [Test]
    public void OnOrBefore_UsesCustomMessage() =>
        Rule.For(_end).OnOrBefore(_start, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void OnOrAfter_EnforcesInclusiveLimit()
    {
        Rule.For(_start.AddDays(1)).OnOrAfter(_start).ShouldBeSuccess();
        Rule.For(_start).OnOrAfter(_start).ShouldBeSuccess();
        Rule.For(_start.AddDays(-1)).OnOrAfter(_start).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain($"must be on or after {_start}");
    }

    [Test]
    public void OnOrAfter_UsesCustomMessage() =>
        Rule.For(_start).OnOrAfter(_end, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void Between_AcceptsBothBoundariesAndInterior()
    {
        Rule.For(_start).Between(_start, _end).ShouldBeSuccess();
        Rule.For(_start.AddDays(1)).Between(_start, _end).ShouldBeSuccess();
        Rule.For(_end).Between(_start, _end).ShouldBeSuccess();
    }

    [Test]
    public void Between_RejectsBelowMinimum() =>
        Rule.For(_start.AddDays(-1)).Between(_start, _end).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain($"must be between {_start} and {_end}");

    [Test]
    public void Between_RejectsAboveMaximum() =>
        Rule.For(_end.AddDays(1)).Between(_start, _end).ShouldBeFailureOfType<RuleFailure>();

    [Test]
    public void Between_UsesCustomMessage() =>
        Rule.For(_start.AddDays(-1)).Between(_start, _end, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);
}
