using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace Eithers;

/// <summary>
/// Represents a value of one of two possible types (a disjoint union).
/// The left type is typically the canonical success type, while the right type is typically used for failure.
/// Use an either type when you want to return a value that can be one of two types, but not both.
/// The left type is typically a single possible value, while the right type might be a union of multiple possible non success return values.
/// </summary>
[DebuggerDisplay("{DebuggerToString(),nq}")]
public readonly union Either<TLeft, TRight>(TLeft, TRight) where TLeft : notnull where TRight : notnull
{
    public bool IsLeft => this is TLeft;

    public bool IsRight => this is TRight;
    
    public bool TryGetLeft([NotNullWhen(true)] out TLeft? left)
    {
        if (this is TLeft l)
        {
            left = l;
            return true;
        }
        left = default;
        return false;
    }
    
    public bool TryGetRight([NotNullWhen(true)] out TRight? right)
    {
        if (this is TRight r)
        {
            right = r;
            return true;
        }
        right = default;
        return false;
    }

    /// <summary>
    /// Debugger string representation of the object.
    /// </summary>
    internal string DebuggerToString() => this switch
    {
        TLeft left => $"Left: {left}",
        TRight right => $"Right: {right}"
    };
}
