using System.Xml.Linq;
using CurveEditor.Core;
using CurveGeometry;

namespace DesignPatterns.Tests;

public sealed class GeometryTests
{
    [Fact]
    public void LineAndBezierUseTheExpectedEndpointsAndMidpoint()
    {
        var start = new CurvePoint(0, 0);
        var end = new CurvePoint(4, 0);
        var line = new LineSegment(start, end);
        var bezier = new CubicBezier(start, new CurvePoint(0, 4), new CurvePoint(4, 4), end);

        Assert.Equal(start, bezier.PointAt(0));
        Assert.Equal(end, bezier.PointAt(1));
        Assert.Equal(new CurvePoint(2, 3), bezier.PointAt(0.5));
        Assert.Equal(new CurvePoint(2, 0), line.PointAt(0.5));
        Assert.Equal(new[] { start, new CurvePoint(2, 0), end }, line.Sample(2));
    }

    [Theory]
    [InlineData(-0.001)]
    [InlineData(1.001)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void CurveRejectsInvalidParameters(double parameter)
    {
        var line = new LineSegment(default, new CurvePoint(4, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => line.PointAt(parameter));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CurveFragment(line, 0, parameter));
    }

    [Fact]
    public void LengthAndInverseUseTheSameBoundedApproximation()
    {
        var line = new LineSegment(default, new CurvePoint(3, 4));
        var length = new ArcLengthTable(line);
        Assert.Equal(5, length.TotalLength, 10);
        Assert.Equal(2, new LengthAtParameter().Measure(length, 0.4), 10);
        Assert.Equal(0.4, new ParameterAtLength().Measure(length, 2), 10);
        Assert.Equal(1, length.ParameterAt(length.TotalLength));
        Assert.Throws<ArgumentOutOfRangeException>(() => length.ParameterAt(5.1));

        var bezier = new CubicBezier(default, new CurvePoint(0, 4), new CurvePoint(4, 4), new CurvePoint(4, 0));
        var curvedLength = new ArcLengthTable(bezier);
        Assert.InRange(curvedLength.TotalLength, 4, 12);
        Assert.Equal(0.37, curvedLength.ParameterAt(curvedLength.LengthAt(0.37)), 10);
    }

    [Fact]
    public void DegenerateCurveHasZeroLengthAndMatchesTheStartParameter()
    {
        var point = new CurvePoint(0.3, 0.4);
        var length = new ArcLengthTable(new LineSegment(point, point));

        Assert.Equal(0, length.TotalLength);
        Assert.Equal(0, length.ParameterAt(0));
        Assert.Equal(0, new ArcLengthTable(new CubicBezier(point, point, point, point)).TotalLength);
    }

    [Fact]
    public void FragmentReversalAndTranslationPreserveTheOriginalAndJoinAtEndpoints()
    {
        var line = new LineSegment(default, new CurvePoint(8, 0));
        var fragment = new CurveFragment(line, 0.25, 0.75);
        var translated = new TranslatedCurve(fragment, new CurvePoint(1, 4));
        var reversed = translated.Reversed();

        Assert.Equal(new CurvePoint(3, 4), translated.PointAt(0));
        Assert.Equal(new CurvePoint(7, 4), reversed.PointAt(0));
        Assert.Equal(translated.PointAt(0), reversed.PointAt(1));

        var chain = new FragmentChain();
        Assert.False(chain.RemoveLast());
        chain.Add(fragment);
        chain.Add(fragment.Reversed());

        Assert.Equal(chain.Fragments[0].PointAt(1), chain.Fragments[1].PointAt(0));
        Assert.True(chain.RemoveLast());
        Assert.Single(chain.Fragments);
    }

    [Fact]
    public void SvgExportsLinesAndBeziersInOneDocument()
    {
        string path = Path.Combine(Path.GetTempPath(), $"design-patterns-{Guid.NewGuid():N}.svg");
        try
        {
            var end = new CurvePoint(6.5, 3.25);
            SvgExporter.Save(path, [new LineSegment(default, end), new CubicBezier(default, default, end, end)],
                100, 80, "green", false);
            XNamespace svg = "http://www.w3.org/2000/svg";
            var root = XDocument.Load(path).Root!;
            var paths = root.Elements(svg + "polyline").ToArray();
            Assert.Equal("0 0 100 80", (string?)root.Attribute("viewBox"));
            Assert.Equal(2, paths.Length);
            Assert.All(paths, item => Assert.EndsWith("6.5,3.25", (string)item.Attribute("points")!));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
