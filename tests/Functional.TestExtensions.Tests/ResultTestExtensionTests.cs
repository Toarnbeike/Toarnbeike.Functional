using Shouldly;
using Toarnbeike.Results;

namespace Toarnbeike.Functional.TestExtensions;

/// <summary>
/// Tests for the <see cref="ResultTestExtensions"/> class.
/// </summary>
public class ResultTestExtensionTests
{
    private readonly Result _some = Result.Success();
    private readonly Result _failure = new DomainFailure("Domain failure");
    private readonly Result _testFailure = TestFailure.Instance;
    private readonly Result _systemFailure = new SystemFailure("System", "System Failure");

    [Test]
    public void ShouldBeSuccess_Should_NotThrow_WhenResultIsSuccess()
    {
        Should.NotThrow(() => _some.ShouldBeSuccess());
    }

    [Test]
    public void ShouldBeSuccess_Should_ThrowException_WhenResultIsFailure()
    {
        var exception = Should.Throw<AssertionFailedException>(() => _failure.ShouldBeSuccess());
        exception.Message.ShouldContain("Expected Success but got Failure");
        exception.Message.ShouldContain("Domain failure");
    }

    [Test]
    public void ShouldBeFailure_Should_ReturnFailure_WhenResultIsFailure()
    {
        var result = _failure.ShouldBeFailure();
        result.ShouldBeOfType<DomainFailure>();
        result.Message.ShouldBe("Domain failure");
    }

    [Test]
    public void ShouldBeFailure_Should_ThrowException_WhenResultIsSuccess()
    {
        var exception = Should.Throw<AssertionFailedException>(() => _some.ShouldBeFailure());
        exception.Message.ShouldContain("Expected Failure but got Success");
    }

    [Test]
    public void ShouldBeTestFailure_Should_ReturnTestFailure_WhenResultIsTestFailure()
    {
        var result = _testFailure.ShouldBeTestFailure();
        result.ShouldBeOfType<TestFailure>();
        result.Identifier.ShouldBe("TestFailure");
    }

    [Test]
    public void ShouldBeTestFailure_Should_ThrowException_WhenResultIsSuccess()
    {
        var exception = Should.Throw<AssertionFailedException>(() => _some.ShouldBeTestFailure());
        exception.Message.ShouldContain("Expected a TestFailure but got Success");
    }

    [Test]
    public void ShouldBeTestFailure_Should_ThrowException_WhenResultIsDomainFailure()
    {
        var exception = Should.Throw<AssertionFailedException>(() => _failure.ShouldBeTestFailure());
        exception.Message.ShouldContain("Expected a TestFailure");
        exception.Message.ShouldContain("DomainFailure");
    }

    [Test]
    public void ShouldBeFailureOfType_Should_ReturnFailureOfType_WhenResultIsFailureOfType()
    {
        var result = _failure.ShouldBeFailureOfType<DomainFailure>();
        result.ShouldBeOfType<DomainFailure>();
        result.Message.ShouldBe("Domain failure");
    }

    [Test]
    public void ShouldBeFailureOfType_Should_ThrowException_WhenResultIsSuccess()
    {
        var exception = Should.Throw<AssertionFailedException>(() => _some.ShouldBeFailureOfType<DomainFailure>());
        exception.Message.ShouldContain("Expected Failure of type DomainFailure but got Success.");
    }

    [Test]
    public void ShouldBeFailureOfType_Should_ThrowException_WhenResultIsFailureOfDifferentType()
    {
        var exception = Should.Throw<AssertionFailedException>(() => _systemFailure.ShouldBeFailureOfType<DomainFailure>());
        exception.Message.ShouldContain("Expected Failure of type DomainFailure but got SystemFailure.");
    }
}
