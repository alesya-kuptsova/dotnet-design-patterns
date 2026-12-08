using System.Globalization;
using System.Xml.Linq;

namespace CurveGeometry;

public static class SvgExporter
{
    public static void Save(string path, IEnumerable<Curve> curves, int width, int height, string stroke,
        bool dashed)
    {
        XNamespace svg = "http://www.w3.org/2000/svg";
        var root = new XElement(svg + "svg",
            new XAttribute("viewBox", FormattableString.Invariant($"0 0 {width} {height}")),
            new XAttribute("fill", "none"),
            new XAttribute("stroke", stroke));

        if (dashed)
            root.Add(new XAttribute("stroke-dasharray", "4 3"));

        foreach (var curve in curves)
        {
            string points = string.Join(" ", curve.Sample(32).Select(point =>
                string.Create(CultureInfo.InvariantCulture, $"{point.X:G17},{point.Y:G17}")));
            root.Add(new XElement(svg + "polyline", new XAttribute("points", points)));
        }

        new XDocument(root).Save(path);
    }
}
