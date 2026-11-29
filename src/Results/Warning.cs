using System.Diagnostics;

namespace Toarnbeike.Results;

/// <summary>
/// Represents a warning outcome of a Result.
/// Unions the different types of warnings that can occur in the system, such as validation warnings, domain warnings, exceptions, and external system warnings.
/// </summary>
[DebuggerDisplay("{DebuggerToString(),nq}")]
public closed record Warning(string Message)
{
    /// <summary>
    /// Returns the <see cref="Message"/> as the string representation of this warning reason.
    /// </summary>
    public override string ToString() => Message;
    /// <summary>
    /// Debugger string representation of the object.
    /// </summary>
    internal string DebuggerToString() => $"Warning: {Message}";
}
