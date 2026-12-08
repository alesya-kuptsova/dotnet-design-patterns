namespace FigureComposition;

public abstract class Figure
{
    public int AngleCount => SumAngles(new HashSet<Figure>(ReferenceEqualityComparer.Instance));

    internal virtual int SumAngles(HashSet<Figure> path) => 0;

    public IEnumerable<Figure> Traverse() =>
        Traverse(new HashSet<Figure>(ReferenceEqualityComparer.Instance));

    internal virtual IEnumerable<Figure> Traverse(HashSet<Figure> path)
    {
        yield return this;
    }
}

public sealed class Circle : Figure { }

public sealed class Rectangle : Figure
{
    internal override int SumAngles(HashSet<Figure> path) => 4;
}

public sealed class Polygon : Figure
{
    public Polygon(int sides)
    {
        if (sides < 3)
            throw new ArgumentOutOfRangeException(nameof(sides));

        Sides = sides;
    }

    public int Sides { get; }

    internal override int SumAngles(HashSet<Figure> path) => Sides;
}

public sealed class Picture : Figure
{
    private readonly List<Figure> children = [];

    public int ChildCount => children.Count;

    public void Add(Figure figure)
    {
        ArgumentNullException.ThrowIfNull(figure);
        children.Add(figure);
    }

    public bool RemoveLast()
    {
        if (children.Count == 0)
            return false;

        children.RemoveAt(children.Count - 1);
        return true;
    }

    internal override int SumAngles(HashSet<Figure> path)
    {
        if (!path.Add(this))
            return 0;

        try
        {
            return children.Sum(child => child.SumAngles(path));
        }
        finally
        {
            path.Remove(this);
        }
    }

    internal override IEnumerable<Figure> Traverse(HashSet<Figure> path)
    {
        if (!path.Add(this))
            yield break;

        try
        {
            yield return this;
            foreach (var child in children)
                foreach (var descendant in child.Traverse(path))
                    yield return descendant;
        }
        finally
        {
            path.Remove(this);
        }
    }
}
