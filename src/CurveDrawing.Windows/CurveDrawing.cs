using System.Drawing;
using System.Drawing.Drawing2D;
using CurveGeometry;

namespace CurveDrawing.Windows;

public sealed record StrokeStyle(Color Color, DashStyle Dash, LineCap StartCap, LineCap EndCap);

public interface ICurveDrawingSurface
{
    void DrawPath(IReadOnlyList<CurvePoint> points, StrokeStyle stroke);
    void DrawMarker(CurvePoint point, Color color);
}

public sealed class CurveDrawing(ICurveDrawingSurface surface)
{
    public void Draw(Curve curve, StrokeStyle stroke)
    {
        surface.DrawPath(curve.Sample(32), stroke);
        surface.DrawMarker(curve.PointAt(0), Color.Blue);
    }

    public void Mark(CurvePoint point, Color color) => surface.DrawMarker(point, color);
}

public sealed class GdiDrawingSurface(Graphics graphics) : ICurveDrawingSurface
{
    public void DrawPath(IReadOnlyList<CurvePoint> points, StrokeStyle stroke)
    {
        using var pen = new Pen(stroke.Color)
        {
            DashStyle = stroke.Dash,
            StartCap = stroke.StartCap,
            EndCap = stroke.EndCap
        };

        graphics.DrawLines(pen, points.Select(point => new PointF((float)point.X, (float)point.Y)).ToArray());
    }

    public void DrawMarker(CurvePoint point, Color color)
    {
        using var brush = new SolidBrush(color);
        graphics.FillEllipse(brush, (float)point.X - 2, (float)point.Y - 2, 4, 4);
    }
}
