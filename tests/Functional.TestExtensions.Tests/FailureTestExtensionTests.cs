using Shouldly;
using Toarnbeike.Results;

namespace Toarnbeike.Functional.TestExtensions;

public class FailureTestExtensionTests
{
    [Test]
    public void ShouldBeTestFailure_Should_ReturnTestFailure_WhenFailureIsTestFailure()
    {
        var failure = TestFailure.Instance;
        var result = failure.ShouldBeTestFailure();
        result.ShouldBeOfType<TestFailure>();
        result.Identifier.ShouldBe("TestFailure");
    }

    [Test]
    public void ShouldBeTestFailure_Should_ThrowException_WhenFailureIsOfDifferentType()
    {
        var failure = new DomainFailure("Domain failure");
        var exception = Should.Throw<AssertionFailedException>(() => failure.ShouldBeTestFailure());
        exception.Message.ShouldContain("Expected a TestFailure but got DomainFailure.");
    }
}
