using FigureComposition;

namespace DesignPatterns.Tests;

public sealed class FigureCompositionTests
{
    [Fact]
    public void HistoricalCompositionCountsRepeatedSubtrees()
    {
        var first = new Picture();
        first.Add(new Rectangle());
        first.Add(new Circle());

        var second = new Picture();
        second.Add(new Polygon(10));
        second.Add(new Polygon(7));
        second.Add(new Circle());
        second.Add(new Rectangle());

        var root = new Picture();
        root.Add(first);
        root.Add(second);
        root.Add(first);

        Assert.Equal(29, root.AngleCount);
        Assert.Equal(3, root.ChildCount);
        Assert.Equal(12, root.Traverse().Count());
    }

    [Fact]
    public void BackEdgesAreSkippedAndRepeatedTraversalStartsFresh()
    {
        var root = new Picture();
        var child = new Picture();
        var rectangle = new Rectangle();
        child.Add(rectangle);
        child.Add(root);
        root.Add(root);
        root.Add(child);
        root.Add(child);

        using (var cursor = root.Traverse().GetEnumerator())
        {
            Assert.True(cursor.MoveNext());
            Assert.True(cursor.MoveNext());
        }

        Assert.Equal(new Figure[] { root, child, rectangle, child, rectangle }, root.Traverse().ToArray());
        Assert.Equal(8, root.AngleCount);
        Assert.Equal(4, child.AngleCount);
    }

    [Fact]
    public void RemovingTheLastFigureUsesTheCurrentCount()
    {
        var picture = new Picture();
        Assert.False(picture.RemoveLast());
        picture.Add(new Rectangle());
        picture.Add(new Polygon(3));

        Assert.True(picture.RemoveLast());
        Assert.Equal(1, picture.ChildCount);
        Assert.Equal(4, picture.AngleCount);
        Assert.True(picture.RemoveLast());
        Assert.False(picture.RemoveLast());
        Assert.Equal(0, picture.AngleCount);
    }

    [Fact]
    public void InvalidInputsAreRejectedAndDivisibilityCanBeNegated()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Polygon(2));
        Assert.Throws<ArgumentOutOfRangeException>(() => new AngleDivisibility(0));
        Assert.Throws<ArgumentNullException>(() => new Picture().Add(null!));

        var divisible = new AngleDivisibility(4);
        Assert.True(divisible.Matches(new Rectangle()));
        Assert.False(new NegatedAngleDivisibility(4).Matches(new Rectangle()));
        Assert.True(new NegatedAngleDivisibility(4).Matches(new Polygon(3)));
    }

    [Fact]
    public void TextReportIncludesWholeTraversal()
    {
        var picture = new Picture();
        picture.Add(new Rectangle());
        using var output = new StringWriter();

        FigureReport.Write(picture, output);

        Assert.Equal($"Picture: 4 angles, 1 direct children.{Environment.NewLine}" +
            $"Rectangle: 4 angles, 0 direct children.{Environment.NewLine}", output.ToString());
    }
}
