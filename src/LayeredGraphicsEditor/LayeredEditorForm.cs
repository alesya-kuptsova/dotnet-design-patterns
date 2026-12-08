using System.Drawing.Drawing2D;
using CurveGeometry;
using LayeredGraphicsEditor.Rendering;

namespace LayeredGraphicsEditor;

public partial class LayeredEditorForm : Form
{
    private static readonly DrawingScheme PrimaryScheme =
        new(Color.Green, DashStyle.Solid, LineCap.RoundAnchor, LineCap.ArrowAnchor);

    private static readonly DrawingScheme SecondaryScheme =
        new(Color.Black, DashStyle.Dash, LineCap.SquareAnchor, LineCap.SquareAnchor);

    private readonly List<IVisualCurve> primaryCurves = [];
    private readonly List<IVisualCurve> secondaryCurves = [];

    public LayeredEditorForm() => InitializeComponent();

    private void AddPrimaryLine(object? sender, EventArgs args) =>
        AddCurve(primaryCanvas, primaryCurves, bezier: false);

    private void AddSecondaryLine(object? sender, EventArgs args) =>
        AddCurve(secondaryCanvas, secondaryCurves, bezier: false);

    private void AddPrimaryBezier(object? sender, EventArgs args) =>
        AddCurve(primaryCanvas, primaryCurves, bezier: true);

    private void AddSecondaryBezier(object? sender, EventArgs args) =>
        AddCurve(secondaryCanvas, secondaryCurves, bezier: true);

    private static void AddCurve(Control canvas, List<IVisualCurve> curves, bool bezier)
    {
        Size size = canvas.ClientSize;
        if (size.Width <= 0 || size.Height <= 0)
            return;

        CurvePoint RandomPoint() => new(Random.Shared.Next(size.Width), Random.Shared.Next(size.Height));
        Curve geometry = bezier
            ? new CubicBezier(RandomPoint(), RandomPoint(), RandomPoint(), RandomPoint())
            : new LineSegment(RandomPoint(), RandomPoint());

        curves.Add(new VisualCurve(geometry));
        canvas.Invalidate();
    }

    private void PaintPrimary(object? sender, PaintEventArgs args)
    {
        foreach (var curve in primaryCurves)
            curve.Draw(args.Graphics, PrimaryScheme);
    }

    private void PaintSecondary(object? sender, PaintEventArgs args)
    {
        foreach (var curve in secondaryCurves)
            curve.Draw(args.Graphics, SecondaryScheme);
    }

    private void SavePrimarySvg(object? sender, EventArgs args) =>
        SaveSvg(primaryCurves, primaryCanvas, "green", false);

    private void SaveSecondarySvg(object? sender, EventArgs args) =>
        SaveSvg(secondaryCurves, secondaryCanvas, "black", true);

    private void SaveSvg(List<IVisualCurve> curves, Control canvas, string stroke, bool dashed)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Save curves as SVG",
            Filter = "SVG files (*.svg)|*.svg",
            DefaultExt = "svg",
            AddExtension = true
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            SvgExporter.Save(dialog.FileName, curves.Select(curve => curve.Geometry),
                canvas.ClientSize.Width, canvas.ClientSize.Height, stroke, dashed);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, exception.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
