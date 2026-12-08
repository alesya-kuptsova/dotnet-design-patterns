using CurveGeometry;

namespace CurveEditor.Core;

public interface ICurveMeasurement
{
    double Measure(ArcLengthTable curve, double input);
}

public sealed class LengthAtParameter : ICurveMeasurement
{
    public double Measure(ArcLengthTable curve, double input) => curve.LengthAt(input);
}

public sealed class ParameterAtLength : ICurveMeasurement
{
    public double Measure(ArcLengthTable curve, double input) => curve.ParameterAt(input);
}

public sealed class ArcLengthTable
{
    private const int SegmentCount = 256;
    private readonly double[] lengths = new double[SegmentCount + 1];

    public ArcLengthTable(Curve curve)
    {
        ArgumentNullException.ThrowIfNull(curve);
        var points = curve.Sample(SegmentCount);
        for (int index = 1; index < points.Length; index++)
        {
            lengths[index] = lengths[index - 1] + points[index - 1].DistanceTo(points[index]);
            if (!double.IsFinite(lengths[index]))
                throw new ArgumentException("The curve length is outside the supported range.", nameof(curve));
        }
    }

    public double TotalLength => lengths[^1];

    public double LengthAt(double parameter)
    {
        if (!double.IsFinite(parameter) || parameter < 0 || parameter > 1)
            throw new ArgumentOutOfRangeException(nameof(parameter));
        if (parameter == 1)
            return TotalLength;

        double position = parameter * SegmentCount;
        int index = (int)position;
        return lengths[index] + (position - index) * (lengths[index + 1] - lengths[index]);
    }

    public double ParameterAt(double length)
    {
        if (!double.IsFinite(length) || length < 0 || length > TotalLength)
            throw new ArgumentOutOfRangeException(nameof(length));
        if (length == 0)
            return 0;
        if (length == TotalLength)
            return 1;

        int lower = 0;
        int upper = SegmentCount;
        while (upper - lower > 1)
        {
            int middle = (lower + upper) / 2;
            if (lengths[middle] < length)
                lower = middle;
            else
                upper = middle;
        }

        double fraction = (length - lengths[lower]) / (lengths[upper] - lengths[lower]);
        return (lower + fraction) / SegmentCount;
    }
}
