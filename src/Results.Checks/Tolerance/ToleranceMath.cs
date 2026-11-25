using System.Numerics;

namespace Toarnbeike.Results.Checks.Tolerance;

/// <summary>
/// A helper struct for performing mathematical operations with tolerance on a value of type T.
/// </summary>
/// <typeparam name="T">The type of the value being operated on.</typeparam>
internal static class ToleranceMath<T> where T : INumber<T>, IMinMaxValue<T>
{
    public static T Subtract(T value, T subtraction)
    {
        // If the provided value would become less than the minimum value of type T after subtraction, return the minimum value of type T instead.
        return value.CompareTo(T.MinValue + subtraction) < 0 ? T.MinValue : value - subtraction;
    }

    public static T Add(T value, T addition)
    {
        // If the provided value would become greater than the maximum value of type T after addition, return the maximum value of type T instead.
        return value.CompareTo(T.MaxValue - addition) > 0 ? T.MaxValue : value + addition;
    }
}