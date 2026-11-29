using Toarnbeike.Functional.TestExtensions;

namespace Toarnbeike.Rules.Extensions;

public class DateTimeOffsetExtensionsTests
{
    private readonly DateTimeOffset _start = new(2024, 1, 10, 12, 0, 0, TimeSpan.FromHours(2));
    private readonly DateTimeOffset _end = new(2024, 1, 20, 12, 0, 0, TimeSpan.FromHours(2));
    private readonly string _message = "Custom offset failure";

    [Test]
    public void OnOrBefore_EnforcesInclusiveLimit()
    {
        Rule.For(_start.AddTicks(-1)).OnOrBefore(_start).ShouldBeSuccess();
        Rule.For(_start.ToOffset(TimeSpan.Zero)).OnOrBefore(_start).ShouldBeSuccess();
        Rule.For(_start.AddTicks(1)).OnOrBefore(_start).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain($"must be on or before {_start}");
    }

    [Test]
    public void OnOrBefore_UsesCustomMessage() =>
        Rule.For(_end).OnOrBefore(_start, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void OnOrAfter_EnforcesInclusiveLimit()
    {
        Rule.For(_start.AddTicks(1)).OnOrAfter(_start).ShouldBeSuccess();
        Rule.For(_start.ToOffset(TimeSpan.Zero)).OnOrAfter(_start).ShouldBeSuccess();
        Rule.For(_start.AddTicks(-1)).OnOrAfter(_start).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain($"must be on or after {_start}");
    }

    [Test]
    public void OnOrAfter_UsesCustomMessage() =>
        Rule.For(_start).OnOrAfter(_end, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void Between_AcceptsBothBoundariesAndInterior()
    {
        Rule.For(_start.ToOffset(TimeSpan.Zero)).Between(_start, _end).ShouldBeSuccess();
        Rule.For(_start.AddTicks(1)).Between(_start, _end).ShouldBeSuccess();
        Rule.For(_end).Between(_start, _end).ShouldBeSuccess();
    }

    [Test]
    public void Between_RejectsBelowMinimum() =>
        Rule.For(_start.AddTicks(-1)).Between(_start, _end).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain($"must be between {_start} and {_end}");

    [Test]
    public void Between_RejectsAboveMaximum() =>
        Rule.For(_end.AddTicks(1)).Between(_start, _end).ShouldBeFailureOfType<RuleFailure>();

    [Test]
    public void Between_UsesCustomMessage() =>
        Rule.For(_start.AddTicks(-1)).Between(_start, _end, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);
}
