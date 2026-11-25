namespace Toarnbeike.Results.Checks.Tolerance;

public class ToleranceMathTests
{
    [Test]
    public void Subtract_ShouldReturnMinValue_WhenMinMinusToleranceIsLessThanMinValue()
    {
        double min = double.MinValue + 1; // A value just above the minimum
        double tolerance = 2; // A tolerance that would push the value below the minimum
        double adjustedMin = ToleranceMath<double>.Subtract(min, tolerance);
        adjustedMin.ShouldBe(double.MinValue);
    }

    [Test]
    public void Subtract_ShouldReturnAdjustedValue_WhenMinMinusToleranceIsGreaterThanMinValue()
    {
        double min = 10;
        double tolerance = 2;
        double adjustedMin = ToleranceMath<double>.Subtract(min, tolerance);
        adjustedMin.ShouldBe(8);
    }

    [Test]
    public void Subtract_ShouldReturnMinValue_WhenMinIsMinValueAndToleranceIsPositive()
    {
        double min = double.MinValue;
        double tolerance = double.Epsilon; // Any positive tolerance
        double adjustedMin = ToleranceMath<double>.Subtract(min, tolerance);
        adjustedMin.ShouldBe(double.MinValue);
    }

    [Test]
    public void Subtract_ShouldReturnAdjustedValue_WhenMinMinusToleranceIsEqualToMinValue()
    {
        double min = double.MinValue + 10;
        double tolerance = 10;
        double adjustedMin = ToleranceMath<double>.Subtract(min, tolerance);
        adjustedMin.ShouldBe(double.MinValue);
    }

    [Test]
    public void Subtract_ShouldReturnMinValue_WhenSubtractingWouldUnderflow()
    {
        double value = double.MinValue;
        double subtraction = double.MaxValue;
        double adjustedValue = ToleranceMath<double>.Subtract(value, subtraction);
        adjustedValue.ShouldBe(double.MinValue);
    }

    [Test]
    public void Subtract_ShouldClampIntegerUnderflow()
    {
        int adjustedValue = ToleranceMath<int>.Subtract(int.MinValue, 1);
        adjustedValue.ShouldBe(int.MinValue);
    }

    [Test]
    public void Subtract_ShouldSubtractIntegerValueWithinRange()
    {
        int adjustedValue = ToleranceMath<int>.Subtract(10, 2);
        adjustedValue.ShouldBe(8);
    }

    [Test]
    public void Add_ShouldReturnMaxValue_WhenMaxPlusToleranceIsGreaterThanMaxValue()
    {
        double max = double.MaxValue - 1; // A value just below the maximum
        double tolerance = 2; // A tolerance that would push the value above the maximum
        double adjustedMax = ToleranceMath<double>.Add(max, tolerance);
        adjustedMax.ShouldBe(double.MaxValue);
    }

    [Test]
    public void Add_ShouldReturnAdjustedValue_WhenMaxPlusToleranceIsLessThanMaxValue()
    {
        double max = 10;
        double tolerance = 2;
        double adjustedMax = ToleranceMath<double>.Add(max, tolerance);
        adjustedMax.ShouldBe(12);
    }

    [Test]
    public void Add_ShouldReturnMaxValue_WhenMaxIsMaxValueAndToleranceIsPositive()
    {
        double max = double.MaxValue;
        double tolerance = 1; // Any positive tolerance
        double adjustedMax = ToleranceMath<double>.Add(max, tolerance);
        adjustedMax.ShouldBe(double.MaxValue);
    }

    [Test]
    public void Add_ShouldReturnAdjustedValue_WhenMaxPlusToleranceIsEqualToMaxValue()
    {
        double max = double.MaxValue - 10;
        double tolerance = 10;
        double adjustedMax = ToleranceMath<double>.Add(max, tolerance);
        adjustedMax.ShouldBe(double.MaxValue);
    }

    [Test]
    public void Add_ShouldReturnMaxValue_WhenAddingWouldOverflow()
    {
        double value = double.MaxValue;
        double addition = double.MaxValue;
        double adjustedValue = ToleranceMath<double>.Add(value, addition);
        adjustedValue.ShouldBe(double.MaxValue);
    }

    [Test]
    public void Add_ShouldClampIntegerOverflow()
    {
        int adjustedValue = ToleranceMath<int>.Add(int.MaxValue, 1);
        adjustedValue.ShouldBe(int.MaxValue);
    }

    [Test]
    public void Add_ShouldAddIntegerValueWithinRange()
    {
        int adjustedValue = ToleranceMath<int>.Add(10, 2);
        adjustedValue.ShouldBe(12);
    }
}
