namespace Toarnbeike.Results.Rules;

public readonly record struct RuleCollection<T>() where T : notnull
{
    private readonly List<Func<T, IResult>> _rules = [];
    public IReadOnlyList<Func<T, IResult>> Build() => _rules;

    public void Add(Func<T, IResult> rule)
    {
        _rules.Add(rule);
    }
}
