using Toarnbeike.Functional.TestExtensions;

namespace Toarnbeike.Rules.Extensions;

public class GuidExtensionsTests
{
    private readonly Guid _version4 = Guid.Parse("12345678-1234-4234-8234-123456789abc");
    private readonly Guid _empty = Guid.Empty;
    private readonly string _message = "Custom GUID failure";

    [Test]
    public void NotEmpty_RejectsEmptyGuid()
    {
        Rule.For(_version4).NotEmpty().ShouldBeSuccess();
        Rule.For(_empty).NotEmpty().ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("cannot be an empty GUID");
    }

    [Test]
    public void NotEmpty_UsesCustomMessage() =>
        Rule.For(_empty).NotEmpty(_message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void Version_RequiresSpecifiedVersion()
    {
        Rule.For(_version4).Version(4).ShouldBeSuccess();
        Rule.For(_version4).Version(7).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must be a version 7 GUID");
    }

    [Test]
    public void Version_UsesCustomMessage() =>
        Rule.For(_version4).Version(7, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);
}
