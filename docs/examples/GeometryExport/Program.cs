using CurveEditor.Core;
using CurveGeometry;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: GeometryExport <output-directory>");
    return 1;
}

Directory.CreateDirectory(args[0]);

var line = new LineSegment(new CurvePoint(20, 130), new CurvePoint(220, 130));
var bezier = new CubicBezier(new CurvePoint(20, 95), new CurvePoint(65, 5),
    new CurvePoint(165, 5), new CurvePoint(220, 95));
SvgExporter.Save(Path.Combine(args[0], "line-and-bezier.svg"), [line, bezier], 240, 155, "#17684b", false);

var chain = new FragmentChain();
chain.Add(new CurveFragment(bezier, 0.2, 0.55));
chain.Add(new CurveFragment(bezier, 0.7, 0.3));
SvgExporter.Save(Path.Combine(args[0], "fragment-chain.svg"), chain.Fragments, 240, 155, "#23559a", false);
return 0;
