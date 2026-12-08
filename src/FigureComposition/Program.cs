using FigureComposition;
using Rectangle = FigureComposition.Rectangle;

var first = new Picture();
first.Add(new Rectangle());
first.Add(new Circle());

var second = new Picture();
second.Add(new Polygon(10));
second.Add(new Polygon(7));
second.Add(new Circle());
second.Add(new Rectangle());

var drawing = new Picture();
drawing.Add(first);
drawing.Add(second);
drawing.Add(first);

FigureReport.Write(drawing, Console.Out);
string outputPath = args.Length > 0
    ? args[0]
    : Path.Combine(Environment.CurrentDirectory, "figure-report.txt");
using var output = File.AppendText(outputPath);
FigureReport.Write(drawing, output);
