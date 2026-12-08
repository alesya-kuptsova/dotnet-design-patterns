using CurveGeometry;

namespace CurveEditor.Core;

public sealed class CurveFragment : Curve
{
    private readonly Curve source;

    public CurveFragment(Curve source, double startParameter, double endParameter)
    {
        ArgumentNullException.ThrowIfNull(source);
        source.PointAt(startParameter);
        source.PointAt(endParameter);

        this.source = source;
        StartParameter = startParameter;
        EndParameter = endParameter;
    }

    public double StartParameter { get; }
    public double EndParameter { get; }

    public CurveFragment Reversed() => new(source, EndParameter, StartParameter);

    protected override CurvePoint Evaluate(double parameter)
    {
        double sourceParameter = (1 - parameter) * StartParameter + parameter * EndParameter;
        return source.PointAt(sourceParameter);
    }
}

public sealed class TranslatedCurve : Curve
{
    private readonly CurveFragment fragment;

    public TranslatedCurve(CurveFragment fragment, CurvePoint offset)
    {
        this.fragment = fragment ?? throw new ArgumentNullException(nameof(fragment));
        Offset = offset;
    }

    public CurvePoint Offset { get; }

    public TranslatedCurve Reversed() => new(fragment.Reversed(), Offset);

    public TranslatedCurve JoinedAfter(Curve previous)
    {
        ArgumentNullException.ThrowIfNull(previous);
        return new TranslatedCurve(fragment, previous.PointAt(1) - fragment.PointAt(0));
    }

    protected override CurvePoint Evaluate(double parameter) => fragment.PointAt(parameter) + Offset;
}

public sealed class FragmentChain
{
    private readonly List<TranslatedCurve> fragments = [];

    public FragmentChain() => Fragments = fragments.AsReadOnly();

    public IReadOnlyList<TranslatedCurve> Fragments { get; }

    public void Add(CurveFragment fragment)
    {
        var positioned = new TranslatedCurve(fragment, default);
        if (fragments.Count > 0)
            positioned = positioned.JoinedAfter(fragments[^1]);

        fragments.Add(positioned);
    }

    public bool RemoveLast()
    {
        if (fragments.Count == 0)
            return false;

        fragments.RemoveAt(fragments.Count - 1);
        return true;
    }
}
