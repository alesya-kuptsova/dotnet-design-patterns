using CurveGeometry;

namespace CurveCommandEditor.Core;

public sealed record CurveEntry(CubicBezier Curve, bool IsVisible);

public interface ICurveCommand
{
    bool Execute(List<CurveEntry> curves);
}

public sealed class ShowCurve(CubicBezier curve) : ICurveCommand
{
    private readonly CubicBezier curve = curve ?? throw new ArgumentNullException(nameof(curve));

    public bool Execute(List<CurveEntry> curves)
    {
        curves.Add(new CurveEntry(curve, true));
        return true;
    }
}

public sealed class ChangeCurve(CubicBezier replacement) : ICurveCommand
{
    private readonly CubicBezier replacement = replacement ?? throw new ArgumentNullException(nameof(replacement));

    public bool Execute(List<CurveEntry> curves)
    {
        if (curves.Count == 0)
            return false;

        curves[^1] = new CurveEntry(replacement, true);
        return true;
    }
}

public sealed class SetCurveVisibility(bool visible, bool allCurves = false) : ICurveCommand
{
    public bool Execute(List<CurveEntry> curves)
    {
        bool changed = false;
        int start = allCurves ? 0 : Math.Max(0, curves.Count - 1);
        for (int index = start; index < curves.Count; index++)
        {
            if (curves[index].IsVisible != visible)
            {
                curves[index] = curves[index] with { IsVisible = visible };
                changed = true;
            }
        }
        return changed;
    }
}
