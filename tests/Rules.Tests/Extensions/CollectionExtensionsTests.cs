using Toarnbeike.Functional.TestExtensions;

namespace Toarnbeike.Rules.Extensions;

public class CollectionExtensionsTests
{
    private readonly IEnumerable<int> _empty = Array.Empty<int>();
    private readonly IEnumerable<int> _one = new[] { 1 };
    private readonly IEnumerable<int> _two = new[] { 1, 2 };
    private readonly IEnumerable<int> _three = new[] { 1, 2, 3 };
    private readonly string _message = "Custom collection failure";

    [Test]
    public void NotEmpty_RequiresAnItem()
    {
        Rule.For(_one).NotEmpty().ShouldBeSuccess();
        Rule.For(_empty).NotEmpty().ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("cannot be empty");
    }

    [Test]
    public void NotEmpty_UsesCustomMessage() =>
        Rule.For(_empty).NotEmpty(_message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void HasAtLeast_EnforcesInclusiveCount()
    {
        Rule.For(_one).HasAtLeast(1).ShouldBeSuccess();
        Rule.For(_two).HasAtLeast(1).ShouldBeSuccess();
        Rule.For(_empty).HasAtLeast(1).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must contain at least 1 items");
    }

    [Test]
    public void HasAtLeast_UsesCustomMessage() =>
        Rule.For(_empty).HasAtLeast(1, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void HasAtMost_EnforcesInclusiveCount()
    {
        Rule.For(_one).HasAtMost(1).ShouldBeSuccess();
        Rule.For(_empty).HasAtMost(1).ShouldBeSuccess();
        Rule.For(_two).HasAtMost(1).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must contain at most 1 items");
    }

    [Test]
    public void HasAtMost_UsesCustomMessage() =>
        Rule.For(_two).HasAtMost(1, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void HasBetween_AcceptsBothBoundariesAndInterior()
    {
        Rule.For(_one).HasBetween(1, 3).ShouldBeSuccess();
        Rule.For(_two).HasBetween(1, 3).ShouldBeSuccess();
        Rule.For(_three).HasBetween(1, 3).ShouldBeSuccess();
    }

    [Test]
    public void HasBetween_RejectsBelowMinimum() =>
        Rule.For(_empty).HasBetween(1, 2).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must contain between 1 and 2 items");

    [Test]
    public void HasBetween_RejectsAboveMaximum() =>
        Rule.For(_three).HasBetween(1, 2).ShouldBeFailureOfType<RuleFailure>();

    [Test]
    public void HasBetween_UsesCustomMessage() =>
        Rule.For(_empty).HasBetween(1, 2, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void Contains_RequiresExpectedItem()
    {
        Rule.For(_two).Contains(2).ShouldBeSuccess();
        Rule.For(_one).Contains(2).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must contain the item '2'");
    }

    [Test]
    public void Contains_UsesCustomMessage() =>
        Rule.For(_one).Contains(2, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void NotContains_RejectsUnexpectedItem()
    {
        Rule.For(_one).NotContains(2).ShouldBeSuccess();
        Rule.For(_two).NotContains(2).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must not contain the item '2'");
    }

    [Test]
    public void NotContains_UsesCustomMessage() =>
        Rule.For(_two).NotContains(2, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);
}
