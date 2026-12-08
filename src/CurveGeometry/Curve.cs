namespace CurveGeometry;

public readonly record struct CurvePoint
{
    public CurvePoint(double x, double y)
    {
        if (!double.IsFinite(x))
            throw new ArgumentOutOfRangeException(nameof(x));
        if (!double.IsFinite(y))
            throw new ArgumentOutOfRangeException(nameof(y));
        X = x;
        Y = y;
    }

    public double X { get; }
    public double Y { get; }

    public static CurvePoint operator +(CurvePoint left, CurvePoint right) =>
        new(left.X + right.X, left.Y + right.Y);

    public static CurvePoint operator -(CurvePoint left, CurvePoint right) =>
        new(left.X - right.X, left.Y - right.Y);

    public double DistanceTo(CurvePoint other)
    {
        double x = Math.Abs(other.X - X);
        double y = Math.Abs(other.Y - Y);
        double scale = Math.Max(x, y);
        if (scale == 0 || !double.IsFinite(scale))
            return scale;

        return scale * Math.Sqrt(Math.Pow(x / scale, 2) + Math.Pow(y / scale, 2));
    }
}

public abstract class Curve
{
    public CurvePoint PointAt(double parameter)
    {
        if (!double.IsFinite(parameter) || parameter < 0 || parameter > 1)
            throw new ArgumentOutOfRangeException(nameof(parameter));

        return Evaluate(parameter);
    }

    protected abstract CurvePoint Evaluate(double parameter);

    public CurvePoint[] Sample(int segmentCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(segmentCount);
        var points = new CurvePoint[checked(segmentCount + 1)];
        for (int index = 0; index < points.Length; index++)
            points[index] = PointAt((double)index / segmentCount);

        return points;
    }
}

public sealed class LineSegment(CurvePoint start, CurvePoint end) : Curve
{
    protected override CurvePoint Evaluate(double parameter)
    {
        if (start == end)
            return start;

        double complement = 1 - parameter;
        return new CurvePoint(complement * start.X + parameter * end.X,
            complement * start.Y + parameter * end.Y);
    }
}

public sealed class CubicBezier(CurvePoint start, CurvePoint firstControl, CurvePoint secondControl,
    CurvePoint end) : Curve
{
    protected override CurvePoint Evaluate(double parameter)
    {
        if (start == firstControl && start == secondControl && start == end)
            return start;

        double complement = 1 - parameter;
        double startWeight = complement * complement * complement;
        double firstWeight = 3 * parameter * complement * complement;
        double secondWeight = 3 * parameter * parameter * complement;
        double endWeight = parameter * parameter * parameter;
        return new CurvePoint(
            startWeight * start.X + firstWeight * firstControl.X + secondWeight * secondControl.X + endWeight * end.X,
            startWeight * start.Y + firstWeight * firstControl.Y + secondWeight * secondControl.Y + endWeight * end.Y);
    }
}
