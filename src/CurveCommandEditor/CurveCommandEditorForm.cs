using System.Drawing.Drawing2D;
using CurveCommandEditor.Core;
using CurveDrawing.Windows;
using CurveGeometry;

namespace CurveCommandEditor;

public partial class CurveCommandEditorForm : Form
{
    private static readonly StrokeStyle Stroke =
        new(Color.Green, DashStyle.Solid, LineCap.RoundAnchor, LineCap.ArrowAnchor);

    private readonly CommandHistory history = new();

    public CurveCommandEditorForm()
    {
        InitializeComponent();
        RefreshScene();
    }

    private void PaintCanvas(object? sender, PaintEventArgs args)
    {
        var drawing = new global::CurveDrawing.Windows.CurveDrawing(new GdiDrawingSurface(args.Graphics));
        foreach (var entry in history.Curves)
            if (entry.IsVisible)
                drawing.Draw(entry.Curve, Stroke);
    }

    private void ShowNewCurve(object? sender, EventArgs args) => Apply(new ShowCurve(CreateCurve()));

    private void ChangeLastCurve(object? sender, EventArgs args) => Apply(new ChangeCurve(CreateCurve()));

    private void ToggleLastCurve(object? sender, EventArgs args)
    {
        if (history.Curves.Count > 0)
            Apply(new SetCurveVisibility(!history.Curves[^1].IsVisible));
    }

    private void ToggleAllCurves(object? sender, EventArgs args) =>
        Apply(new SetCurveVisibility(!history.Curves.Any(entry => entry.IsVisible), allCurves: true));

    private void UndoCommand(object? sender, EventArgs args)
    {
        if (history.Undo())
            RefreshScene();
    }

    private void Apply(ICurveCommand command)
    {
        if (history.Execute(command))
            RefreshScene();
    }

    private void RefreshScene()
    {
        bool hasCurves = history.Curves.Count > 0;
        changeCurveButton.Enabled = hasCurves;
        toggleLastButton.Enabled = hasCurves;
        toggleLastButton.Text = hasCurves && history.Curves[^1].IsVisible ? "Hide last" : "Show last";
        toggleAllButton.Enabled = hasCurves;
        toggleAllButton.Text = history.Curves.Any(entry => entry.IsVisible) ? "Hide all" : "Show all";
        undoButton.Enabled = history.UndoCount > 0;
        canvas.Invalidate();
    }

    private CubicBezier CreateCurve()
    {
        CurvePoint RandomPoint() => new(
            Random.Shared.Next(canvas.ClientSize.Width), Random.Shared.Next(canvas.ClientSize.Height));

        return new CubicBezier(RandomPoint(), RandomPoint(), RandomPoint(), RandomPoint());
    }
}
