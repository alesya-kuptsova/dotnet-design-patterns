using System.Drawing;
using System.Drawing.Drawing2D;
using CurveGeometry;

namespace LayeredGraphicsEditor.Rendering;

public sealed record DrawingScheme(Color Color, DashStyle Dash, LineCap StartCap, LineCap EndCap);

public interface IVisualCurve
{
    Curve Geometry { get; }
    void Draw(Graphics graphics, DrawingScheme scheme);
}

public sealed class VisualCurve(Curve geometry) : IVisualCurve
{
    public Curve Geometry { get; } = geometry ?? throw new ArgumentNullException(nameof(geometry));

    public void Draw(Graphics graphics, DrawingScheme scheme)
    {
        using var pen = new Pen(scheme.Color)
        {
            DashStyle = scheme.Dash,
            StartCap = scheme.StartCap,
            EndCap = scheme.EndCap
        };
        var points = Geometry.Sample(32).Select(point => new PointF((float)point.X, (float)point.Y)).ToArray();
        graphics.DrawLines(pen, points);
    }
}
