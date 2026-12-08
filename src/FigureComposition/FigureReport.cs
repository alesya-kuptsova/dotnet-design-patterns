namespace FigureComposition;

public static class FigureReport
{
    public static void Write(Figure root, TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(output);

        foreach (var figure in root.Traverse())
        {
            int childCount = figure is Picture picture ? picture.ChildCount : 0;
            output.WriteLine($"{figure.GetType().Name}: {figure.AngleCount} angles, {childCount} direct children.");
        }
    }
}
