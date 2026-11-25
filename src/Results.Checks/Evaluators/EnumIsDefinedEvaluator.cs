namespace Toarnbeike.Results.Checks.Evaluators;

/// <summary>
/// Evaluator that evaluates if the enum value is defined in its enumeration type.
/// The inverse parameter can be used tot invert the evaulation result, allowing for "not defined" checks.
/// </summary>
/// <typeparam name="TEnum">The type of the enumeration.</typeparam>
internal sealed class EnumIsDefinedEvaluator<TEnum> : IEvaluator<TEnum> where TEnum : struct, Enum
{
    /// <inheritdoc/>
    public EvaluationResult<TEnum> Evaluate(TEnum value, bool inverse = false)
    {
        var isDefined = Enum.IsDefined(value);
        return EvaluationResult<TEnum>.Create(
            attemptedValue: value,
            isValid: inverse ? !isDefined : isDefined,
            evaluatorName: nameof(EnumIsDefinedEvaluator<>),
            isInverted: inverse,
            details: [("type", typeof(TEnum).Name)]
        );
    }
}
