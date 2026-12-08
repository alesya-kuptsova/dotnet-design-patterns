using CurveCommandEditor.Core;
using CurveGeometry;

namespace DesignPatterns.Tests;

public sealed class CommandHistoryTests
{
    [Fact]
    public void EmptyHistoryIsSafeAndTheFirstShowCanBeUndone()
    {
        var history = new CommandHistory();

        Assert.False(history.Undo());
        Assert.False(history.Execute(new ChangeCurve(Curve(1))));
        Assert.False(history.Execute(new SetCurveVisibility(false, allCurves: true)));
        Assert.Equal(0, history.UndoCount);
        Assert.Throws<ArgumentNullException>(() => history.Execute(null!));

        var first = Curve(1);
        Assert.True(history.Execute(new ShowCurve(first)));
        Assert.Equal(new CurveEntry(first, true), Assert.Single(history.Curves));
        Assert.True(history.Undo());
        Assert.Empty(history.Curves);
        Assert.False(history.Undo());
    }

    [Fact]
    public void UndoRestoresVisibilityAndThePreviousCurveAcrossOperations()
    {
        var history = new CommandHistory();
        var first = Curve(1);
        var second = Curve(2);
        var replacement = Curve(3);

        history.Execute(new ShowCurve(first));
        history.Execute(new ShowCurve(second));
        history.Execute(new SetCurveVisibility(false));
        history.Execute(new ChangeCurve(replacement));
        history.Execute(new SetCurveVisibility(false, allCurves: true));

        Assert.All(history.Curves, entry => Assert.False(entry.IsVisible));
        Assert.True(history.Undo());
        Assert.Equal(new CurveEntry(replacement, true), history.Curves[1]);
        Assert.True(history.Undo());
        Assert.Equal(new CurveEntry(second, false), history.Curves[1]);
        Assert.True(history.Undo());
        Assert.Equal(new CurveEntry(second, true), history.Curves[1]);
        Assert.True(history.Undo());
        Assert.Equal(new CurveEntry(first, true), Assert.Single(history.Curves));
    }

    [Fact]
    public void ShowingAfterHideIsAnUndoableVisibilityChange()
    {
        var history = new CommandHistory();
        history.Execute(new ShowCurve(Curve(1)));
        history.Execute(new SetCurveVisibility(false));

        Assert.False(history.Execute(new SetCurveVisibility(false)));
        Assert.True(history.Execute(new SetCurveVisibility(true)));
        Assert.True(Assert.Single(history.Curves).IsVisible);
        Assert.True(history.Undo());
        Assert.False(Assert.Single(history.Curves).IsVisible);
    }

    [Fact]
    public void UndoHideAllRestoresMixedVisibilityAndCurveOrder()
    {
        var history = new CommandHistory();
        var first = Curve(1);
        var second = Curve(2);
        history.Execute(new ShowCurve(first));
        history.Execute(new SetCurveVisibility(false));
        history.Execute(new ShowCurve(second));

        Assert.True(history.Execute(new SetCurveVisibility(false, allCurves: true)));
        Assert.All(history.Curves, entry => Assert.False(entry.IsVisible));
        Assert.True(history.Undo());
        Assert.Equal(new[] { new CurveEntry(first, false), new CurveEntry(second, true) }, history.Curves);
    }

    private static CubicBezier Curve(double end) => new(default, default, default, new CurvePoint(end, 0));
}
