namespace FigureComposition;

public interface IFigurePredicate
{
    bool Matches(Figure figure);
}

public class AngleDivisibility : IFigurePredicate
{
    private readonly int divisor;

    public AngleDivisibility(int divisor)
    {
        if (divisor == 0)
            throw new ArgumentOutOfRangeException(nameof(divisor));

        this.divisor = divisor;
    }

    public virtual bool Matches(Figure figure)
    {
        ArgumentNullException.ThrowIfNull(figure);
        return (long)figure.AngleCount % divisor == 0;
    }
}

public sealed class NegatedAngleDivisibility(int divisor) : AngleDivisibility(divisor)
{
    public override bool Matches(Figure figure) => !base.Matches(figure);
}
