using System.Drawing.Drawing2D;
using System.Globalization;
using CurveDrawing.Windows;
using CurveEditor.Core;
using CurveGeometry;

namespace CurveEditor;

public partial class CurveEditorForm : Form
{
    private static readonly StrokeStyle PrimaryStroke =
        new(Color.Green, DashStyle.Solid, LineCap.RoundAnchor, LineCap.ArrowAnchor);

    private static readonly StrokeStyle SecondaryStroke =
        new(Color.Black, DashStyle.Dash, LineCap.SquareAnchor, LineCap.SquareAnchor);

    private static readonly StrokeStyle FragmentStroke =
        new(Color.Red, DashStyle.Dash, LineCap.SquareAnchor, LineCap.SquareAnchor);

    private readonly List<Curve> primaryCurves = [];
    private readonly List<Curve> secondaryCurves = [];
    private readonly List<CurveFragment> fragments = [];
    private readonly List<TranslatedCurve> translations = [];
    private FragmentChain? chain;
    private CurvePoint? midpoint;

    public CurveEditorForm() => InitializeComponent();

    private void PaintPrimary(object? sender, PaintEventArgs args)
    {
        var drawing = new global::CurveDrawing.Windows.CurveDrawing(new GdiDrawingSurface(args.Graphics));
        foreach (var curve in primaryCurves)
            drawing.Draw(curve, PrimaryStroke);
        foreach (var fragment in EditedCurves())
            drawing.Draw(fragment, FragmentStroke);
    }

    private void PaintSecondary(object? sender, PaintEventArgs args)
    {
        var drawing = new global::CurveDrawing.Windows.CurveDrawing(new GdiDrawingSurface(args.Graphics));
        foreach (var curve in secondaryCurves)
            drawing.Draw(curve, SecondaryStroke);
        if (midpoint is CurvePoint point)
            drawing.Mark(point, Color.Red);
    }

    private IEnumerable<Curve> EditedCurves()
    {
        foreach (var fragment in fragments)
            yield return fragment;
        foreach (var translation in translations)
            yield return translation;
        if (chain is not null)
            foreach (var fragment in chain.Fragments)
                yield return fragment;
    }

    private void GenerateCurves(object? sender, EventArgs args)
    {
        FillPanel(primaryCurves, primaryCanvas.ClientSize, bezierFirst: true);
        FillPanel(secondaryCurves, secondaryCanvas.ClientSize, bezierFirst: false);
        chain = null;
        midpoint = null;
        lengthInput.Clear();
        primaryCanvas.Invalidate();
        secondaryCanvas.Invalidate();
    }

    private static void FillPanel(List<Curve> curves, Size bounds, bool bezierFirst)
    {
        curves.Clear();
        if (bounds.Width <= 0 || bounds.Height <= 0)
            return;

        CurvePoint RandomPoint() => new(Random.Shared.Next(bounds.Width), Random.Shared.Next(bounds.Height));
        Curve NewLine() => new LineSegment(RandomPoint(), RandomPoint());
        Curve NewBezier() => new CubicBezier(RandomPoint(), RandomPoint(), RandomPoint(), RandomPoint());
        for (int index = 0; index < 5; index++)
            curves.Add(bezierFirst ? NewBezier() : NewLine());
        for (int index = 0; index < 5; index++)
            curves.Add(bezierFirst ? NewLine() : NewBezier());
    }

    private void SavePrimarySvg(object? sender, EventArgs args) =>
        SaveSvg(primaryCurves.Concat(EditedCurves()), primaryCanvas, "green", false);

    private void SaveSecondarySvg(object? sender, EventArgs args) =>
        SaveSvg(secondaryCurves, secondaryCanvas, "black", true);

    private void SaveSvg(IEnumerable<Curve> curves, Control canvas, string color, bool dashed)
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

        TryEdit(() => SvgExporter.Save(dialog.FileName, curves,
            canvas.ClientSize.Width, canvas.ClientSize.Height, color, dashed));
    }

    private void CalculateLength(object? sender, EventArgs args) =>
        Measure(new LengthAtParameter(), parameterInput, lengthInput);

    private void CalculateParameter(object? sender, EventArgs args) =>
        Measure(new ParameterAtLength(), lengthInput, parameterInput);

    private void Measure(ICurveMeasurement strategy, TextBox input, TextBox output) =>
        TryEdit(() =>
        {
            var curve = Select(secondaryCurves, measurementIndexInput, "Scheme 2 curve");
            var table = new ArcLengthTable(curve);
            output.Text = strategy.Measure(table, ReadNumber(input)).ToString("G17", CultureInfo.CurrentCulture);
        });

    private void MarkMidpoint(object? sender, EventArgs args) =>
        TryEdit(() =>
        {
            midpoint = Select(secondaryCurves, measurementIndexInput, "Scheme 2 curve").PointAt(0.5);
            secondaryCanvas.Invalidate();
        });

    private void AddFragment(object? sender, EventArgs args) =>
        TryEdit(() =>
        {
            var curve = Select(primaryCurves, fragmentCurveIndexInput, "Scheme 1 curve");
            fragments.Add(new CurveFragment(curve, ReadNumber(fragmentStartInput), ReadNumber(fragmentEndInput)));
            primaryCanvas.Invalidate();
        });

    private void TranslateFragment(object? sender, EventArgs args) =>
        TryEdit(() =>
        {
            var fragment = Select(fragments, fragmentIndexInput, "source fragment");
            var offset = new CurvePoint(ReadPixelOffset(offsetXInput), ReadPixelOffset(offsetYInput));
            translations.Add(new TranslatedCurve(fragment, offset));
            primaryCanvas.Invalidate();
        });

    private void ReverseFragment(object? sender, EventArgs args) =>
        TryEdit(() =>
        {
            int index = ReadIndex(fragmentIndexInput, translations.Count, "translated fragment");
            translations[index] = translations[index].Reversed();
            primaryCanvas.Invalidate();
        });

    private void JoinFragments(object? sender, EventArgs args) =>
        TryEdit(() =>
        {
            int first = ReadIndex(fragmentIndexInput, translations.Count, "translated fragment");
            int second = ReadIndex(joinIndexInput, translations.Count, "second translated fragment");
            if (first == second)
                throw new ArgumentException("Choose two different translated fragments.");

            translations[second] = translations[second].JoinedAfter(translations[first]);
            primaryCanvas.Invalidate();
        });

    private void BuildChain(object? sender, EventArgs args) =>
        TryEdit(() =>
        {
            var joined = new FragmentChain();
            foreach (var input in new[] { chainFirstIndexInput, chainSecondIndexInput, chainThirdIndexInput })
                joined.Add(new CurveFragment(Select(primaryCurves, input, "chain curve"), 0, 1));

            chain = joined;
            primaryCanvas.Invalidate();
        });

    private static T Select<T>(IReadOnlyList<T> items, TextBox input, string itemName) =>
        items[ReadIndex(input, items.Count, itemName)];

    private static int ReadIndex(TextBox input, int count, string itemName)
    {
        if (count == 0)
            throw new ArgumentException($"No {itemName} is available to select.");
        if (!int.TryParse(input.Text, out int index) || index < 0 || index >= count)
            throw new ArgumentException($"Enter a zero-based index from 0 to {count - 1} for the {itemName}.");

        return index;
    }

    private static int ReadPixelOffset(TextBox input)
    {
        if (!int.TryParse(input.Text, out int offset))
            throw new ArgumentException("Enter a whole number for the pixel offset.");

        return offset;
    }

    private static double ReadNumber(TextBox input)
    {
        const NumberStyles style = NumberStyles.Float;
        if ((!double.TryParse(input.Text, style, CultureInfo.CurrentCulture, out double number) &&
             !double.TryParse(input.Text, style, CultureInfo.InvariantCulture, out number)) ||
            !double.IsFinite(number))
        {
            throw new ArgumentException("Enter a finite number.");
        }
        return number;
    }

    private void TryEdit(Action operation)
    {
        try
        {
            operation();
        }
        catch (Exception exception) when (exception is ArgumentException or IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, exception.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
