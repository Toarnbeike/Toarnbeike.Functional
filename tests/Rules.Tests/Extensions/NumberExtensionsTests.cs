using Toarnbeike.Functional.TestExtensions;

namespace Toarnbeike.Rules.Extensions;

public class NumberExtensionsTests
{
    private readonly int _min = 10;
    private readonly int _max = 20;
    private readonly int _tolerance = 2;
    private readonly string _message = "Custom number failure";

    [Test]
    public void GreaterThan_RequiresStrictlyGreaterValue()
    {
        Rule.For(_min + 1).GreaterThan(_min).ShouldBeSuccess();
        Rule.For(_min).GreaterThan(_min).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must be greater than 10");
        Rule.For(_min - 1).GreaterThan(_min).ShouldBeFailureOfType<RuleFailure>();
    }

    [Test]
    public void GreaterThan_UsesCustomMessage() =>
        Rule.For(_min).GreaterThan(_min, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void AtLeast_EnforcesInclusiveLimit()
    {
        Rule.For(_min).AtLeast(_min).ShouldBeSuccess();
        Rule.For(_max).AtLeast(_min).ShouldBeSuccess();
        Rule.For(_min - 1).AtLeast(_min).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must be at least 10");
    }

    [Test]
    public void AtLeast_UsesCustomMessage() =>
        Rule.For(_min - 1).AtLeast(_min, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void AtLeast_WithTolerance_EnforcesAdjustedInclusiveLimit()
    {
        Rule.For(_min).AtLeast(_min, _tolerance).ShouldBeSuccess();
        Rule.For(_min - _tolerance).AtLeast(_min, _tolerance).ShouldBeSuccess();
        Rule.For(_min - _tolerance - 1).AtLeast(_min, _tolerance).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must be at least 10 with a tolerance of 2");
        Rule.For(int.MinValue).AtLeast(int.MinValue, _tolerance).ShouldBeSuccess();
    }

    [Test]
    public void AtLeast_WithTolerance_UsesCustomMessage() =>
        Rule.For(_min - _tolerance - 1).AtLeast(_min, _tolerance, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void AtLeast_WithNegativeTolerance_Throws() =>
        Should.Throw<ArgumentOutOfRangeException>(() => Rule.For(_min).AtLeast(_min, -1)).ParamName.ShouldBe("tolerance");

    [Test]
    public void AtMost_EnforcesInclusiveLimit()
    {
        Rule.For(_max).AtMost(_max).ShouldBeSuccess();
        Rule.For(_min).AtMost(_max).ShouldBeSuccess();
        Rule.For(_max + 1).AtMost(_max).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must be at most 20");
    }

    [Test]
    public void AtMost_UsesCustomMessage() =>
        Rule.For(_max + 1).AtMost(_max, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void AtMost_WithTolerance_EnforcesAdjustedInclusiveLimit()
    {
        Rule.For(_max).AtMost(_max, _tolerance).ShouldBeSuccess();
        Rule.For(_max + _tolerance).AtMost(_max, _tolerance).ShouldBeSuccess();
        Rule.For(_max + _tolerance + 1).AtMost(_max, _tolerance).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must be at most 20 with a tolerance of 2");
        Rule.For(int.MaxValue).AtMost(int.MaxValue, _tolerance).ShouldBeSuccess();
    }

    [Test]
    public void AtMost_WithTolerance_UsesCustomMessage() =>
        Rule.For(_max + _tolerance + 1).AtMost(_max, _tolerance, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void AtMost_WithNegativeTolerance_Throws() =>
        Should.Throw<ArgumentOutOfRangeException>(() => Rule.For(_max).AtMost(_max, -1)).ParamName.ShouldBe("tolerance");

    [Test]
    public void LessThan_RequiresStrictlyLowerValue()
    {
        Rule.For(_max - 1).LessThan(_max).ShouldBeSuccess();
        Rule.For(_max).LessThan(_max).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must be less than 20");
        Rule.For(_max + 1).LessThan(_max).ShouldBeFailureOfType<RuleFailure>();
    }

    [Test]
    public void LessThan_UsesCustomMessage() =>
        Rule.For(_max).LessThan(_max, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void Between_AcceptsBothBoundariesAndInterior()
    {
        Rule.For(_min).Between(_min, _max).ShouldBeSuccess();
        Rule.For(_min + 1).Between(_min, _max).ShouldBeSuccess();
        Rule.For(_max).Between(_min, _max).ShouldBeSuccess();
    }

    [Test]
    public void Between_RejectsBelowMinimum() =>
        Rule.For(_min - 1).Between(_min, _max).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must be between 10 and 20");

    [Test]
    public void Between_RejectsAboveMaximum() =>
        Rule.For(_max + 1).Between(_min, _max).ShouldBeFailureOfType<RuleFailure>();

    [Test]
    public void Between_UsesCustomMessage() =>
        Rule.For(_min - 1).Between(_min, _max, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void Between_WithTolerance_AcceptsAdjustedBoundariesAndInterior()
    {
        Rule.For(_min - _tolerance).Between(_min, _max, _tolerance).ShouldBeSuccess();
        Rule.For(_min).Between(_min, _max, _tolerance).ShouldBeSuccess();
        Rule.For(_max + _tolerance).Between(_min, _max, _tolerance).ShouldBeSuccess();
        Rule.For(int.MinValue).Between(int.MinValue, int.MaxValue, _tolerance).ShouldBeSuccess();
        Rule.For(int.MaxValue).Between(int.MinValue, int.MaxValue, _tolerance).ShouldBeSuccess();
    }

    [Test]
    public void Between_WithTolerance_RejectsBelowMinimum() =>
        Rule.For(_min - _tolerance - 1).Between(_min, _max, _tolerance).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must be between 10 and 20 with a tolerance of 2");

    [Test]
    public void Between_WithTolerance_RejectsAboveMaximum() =>
        Rule.For(_max + _tolerance + 1).Between(_min, _max, _tolerance).ShouldBeFailureOfType<RuleFailure>();

    [Test]
    public void Between_WithTolerance_UsesCustomMessage() =>
        Rule.For(_min - _tolerance - 1).Between(_min, _max, _tolerance, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void Between_WithNegativeTolerance_Throws() =>
        Should.Throw<ArgumentOutOfRangeException>(() => Rule.For(_min).Between(_min, _max, -1)).ParamName.ShouldBe("tolerance");

    [Test]
    public void EqualTo_AcceptsExpectedAndBothToleranceBoundaries()
    {
        Rule.For(_min).EqualTo(_min, _tolerance).ShouldBeSuccess();
        Rule.For(_min - _tolerance).EqualTo(_min, _tolerance).ShouldBeSuccess();
        Rule.For(_min + _tolerance).EqualTo(_min, _tolerance).ShouldBeSuccess();
        Rule.For(_min).EqualTo(_min, 0).ShouldBeSuccess();
    }

    [Test]
    public void EqualTo_RejectsBelowTolerance() =>
        Rule.For(_min - _tolerance - 1).EqualTo(_min, _tolerance).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must be equal to 10 with a tolerance of 2");

    [Test]
    public void EqualTo_RejectsAboveTolerance() =>
        Rule.For(_min + _tolerance + 1).EqualTo(_min, _tolerance).ShouldBeFailureOfType<RuleFailure>();

    [Test]
    public void EqualTo_UsesCustomMessage() =>
        Rule.For(_max).EqualTo(_min, _tolerance, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void EqualTo_WithNegativeTolerance_Throws() =>
        Should.Throw<ArgumentOutOfRangeException>(() => Rule.For(_min).EqualTo(_min, -1)).ParamName.ShouldBe("tolerance");

    [Test]
    public void NotEqualTo_RejectsExpectedAndBothToleranceBoundaries()
    {
        Rule.For(_min).NotEqualTo(_min, _tolerance).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must not be equal to 10 with a tolerance of 2");
        Rule.For(_min - _tolerance).NotEqualTo(_min, _tolerance).ShouldBeFailureOfType<RuleFailure>();
        Rule.For(_min + _tolerance).NotEqualTo(_min, _tolerance).ShouldBeFailureOfType<RuleFailure>();
        Rule.For(_min).NotEqualTo(_min, 0).ShouldBeFailureOfType<RuleFailure>();
    }

    [Test]
    public void NotEqualTo_AcceptsBelowTolerance() =>
        Rule.For(_min - _tolerance - 1).NotEqualTo(_min, _tolerance).ShouldBeSuccess();

    [Test]
    public void NotEqualTo_AcceptsAboveTolerance() =>
        Rule.For(_min + _tolerance + 1).NotEqualTo(_min, _tolerance).ShouldBeSuccess();

    [Test]
    public void NotEqualTo_UsesCustomMessage() =>
        Rule.For(_min).NotEqualTo(_min, _tolerance, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void NotEqualTo_WithNegativeTolerance_Throws() =>
        Should.Throw<ArgumentOutOfRangeException>(() => Rule.For(_min).NotEqualTo(_min, -1)).ParamName.ShouldBe("tolerance");

    [Test]
    public void MultipleOf_RequiresZeroRemainder()
    {
        Rule.For(_max).MultipleOf(_min).ShouldBeSuccess();
        Rule.For(0).MultipleOf(_min).ShouldBeSuccess();
        Rule.For(_max + 1).MultipleOf(_min).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must be a multiple of 10");
    }

    [Test]
    public void MultipleOf_UsesCustomMessage() =>
        Rule.For(_max + 1).MultipleOf(_min, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void MultipleOf_WithZeroFactor_Throws() =>
        Should.Throw<ArgumentOutOfRangeException>(() => Rule.For(_min).MultipleOf(0)).ParamName.ShouldBe("factor");

    [Test]
    public void MultipleOf_WithNegativeValuesAndFactors_RequiresZeroRemainder()
    {
        Rule.For(-20).MultipleOf(_min).ShouldBeSuccess();
        Rule.For(20).MultipleOf(-_min).ShouldBeSuccess();
        Rule.For(-20).MultipleOf(-_min).ShouldBeSuccess();
        Rule.For(-23).MultipleOf(_min).ShouldBeFailureOfType<RuleFailure>();
        Rule.For(23).MultipleOf(-_min).ShouldBeFailureOfType<RuleFailure>();
        Rule.For(-23).MultipleOf(-_min).ShouldBeFailureOfType<RuleFailure>();
    }

    [Test]
    public void MultipleOf_WithToleranceAndNegativeValue_EnforcesDistanceFromMultiple()
    {
        Rule.For(-_max).MultipleOf(_min, _tolerance).ShouldBeSuccess();
        Rule.For(-_max - _tolerance).MultipleOf(_min, _tolerance).ShouldBeSuccess();
        Rule.For(-_max + _tolerance).MultipleOf(_min, _tolerance).ShouldBeSuccess();
        Rule.For(-3).MultipleOf(_min, _tolerance).ShouldBeFailureOfType<RuleFailure>();
        Rule.For(-_max + _tolerance + 1).MultipleOf(_min, _tolerance).ShouldBeFailureOfType<RuleFailure>();
        Rule.For(-_max - _tolerance - 1).MultipleOf(_min, _tolerance).ShouldBeFailureOfType<RuleFailure>();
    }

    [Test]
    public void MultipleOf_WithToleranceAndNegativeFactor_EnforcesDistanceFromMultiple()
    {
        Rule.For(_max).MultipleOf(-_min, _tolerance).ShouldBeSuccess();
        Rule.For(_max - _tolerance).MultipleOf(-_min, _tolerance).ShouldBeSuccess();
        Rule.For(_max + _tolerance).MultipleOf(-_min, _tolerance).ShouldBeSuccess();
        Rule.For(_max - _tolerance - 1).MultipleOf(-_min, _tolerance).ShouldBeFailureOfType<RuleFailure>();
        Rule.For(_max + _tolerance + 1).MultipleOf(-_min, _tolerance).ShouldBeFailureOfType<RuleFailure>();
    }

    [Test]
    public void MultipleOf_WithToleranceAndNegativeValueAndFactor_EnforcesDistanceFromMultiple()
    {
        Rule.For(-_max).MultipleOf(-_min, _tolerance).ShouldBeSuccess();
        Rule.For(-_max - _tolerance).MultipleOf(-_min, _tolerance).ShouldBeSuccess();
        Rule.For(-_max + _tolerance).MultipleOf(-_min, _tolerance).ShouldBeSuccess();
        Rule.For(-_max - _tolerance - 1).MultipleOf(-_min, _tolerance).ShouldBeFailureOfType<RuleFailure>();
        Rule.For(-_max + _tolerance + 1).MultipleOf(-_min, _tolerance).ShouldBeFailureOfType<RuleFailure>();
    }

    [Test]
    public void MultipleOf_WithTolerance_AcceptsBothRemainderBoundaries()
    {
        Rule.For(_max).MultipleOf(_min, _tolerance).ShouldBeSuccess();
        Rule.For(_max + _tolerance).MultipleOf(_min, _tolerance).ShouldBeSuccess();
        Rule.For(_max - _tolerance).MultipleOf(_min, _tolerance).ShouldBeSuccess();
        Rule.For(_max + _tolerance + 1).MultipleOf(_min, _tolerance).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain("must be a multiple of 10 with a tolerance of 2");
    }

    [Test]
    public void MultipleOf_WithTolerance_UsesCustomMessage() =>
        Rule.For(_max + _tolerance + 1).MultipleOf(_min, _tolerance, _message).ShouldBeFailureOfType<RuleFailure>().Message.ShouldContain(_message);

    [Test]
    public void MultipleOf_WithToleranceAndMinimumFactor_DoesNotOverflow()
    {
        Rule.For(int.MinValue).MultipleOf(int.MinValue, 2).ShouldBeSuccess();
        Rule.For(int.MinValue + 2).MultipleOf(int.MinValue, 2).ShouldBeSuccess();
        Rule.For(int.MinValue + 3).MultipleOf(int.MinValue, 2).ShouldBeFailureOfType<RuleFailure>();
        Rule.For(int.MaxValue).MultipleOf(int.MinValue, 1).ShouldBeSuccess();
        Rule.For(int.MaxValue - 1).MultipleOf(int.MinValue, 1).ShouldBeFailureOfType<RuleFailure>();
    }

    [Test]
    public void MultipleOf_WithUnsignedNumbersAndTolerance_HandlesBothSidesAndLargeTolerance()
    {
        Rule.For(18u).MultipleOf(10u, 2u).ShouldBeSuccess();
        Rule.For(22u).MultipleOf(10u, 2u).ShouldBeSuccess();
        Rule.For(23u).MultipleOf(10u, 2u).ShouldBeFailureOfType<RuleFailure>();
        Rule.For(7u).MultipleOf(10u, 11u).ShouldBeSuccess();
    }

    [Test]
    public void MultipleOf_WithTolerance_RejectsInvalidArguments()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => Rule.For(_min).MultipleOf(_min, -1)).ParamName.ShouldBe("tolerance");
        Should.Throw<ArgumentOutOfRangeException>(() => Rule.For(_min).MultipleOf(0, _tolerance)).ParamName.ShouldBe("factor");
    }

    [Test]
    public void NumericRules_SupportDecimalValues()
    {
        Rule.For(1.25m).Between(1m, 1.5m).ShouldBeSuccess();
        Rule.For(1.25m).EqualTo(1m, 0.25m).ShouldBeSuccess();
        Rule.For(1.26m).EqualTo(1m, 0.25m).ShouldBeFailureOfType<RuleFailure>();
    }
}
