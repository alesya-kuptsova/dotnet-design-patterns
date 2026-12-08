using System.Numerics;

namespace NumericalSequences;

public delegate void SequenceVisitor(BigInteger value);

public interface INumberSequence
{
    IEnumerable<BigInteger> Terms();
}

public abstract class Recurrence : INumberSequence
{
    protected abstract BigInteger First { get; }
    protected abstract BigInteger Second { get; }
    protected abstract BigInteger Next(BigInteger previous, BigInteger current);

    public IEnumerable<BigInteger> Terms()
    {
        BigInteger previous = First;
        BigInteger current = Second;
        yield return previous;
        while (true)
        {
            yield return current;
            (previous, current) = (current, Next(previous, current));
        }
    }
}

public sealed class FibonacciSequence : Recurrence
{
    protected override BigInteger First => 0;
    protected override BigInteger Second => 1;
    protected override BigInteger Next(BigInteger previous, BigInteger current) => previous + current;
}

public sealed class EulerSequence : Recurrence
{
    protected override BigInteger First => 1;
    protected override BigInteger Second => 1;
    protected override BigInteger Next(BigInteger previous, BigInteger current) => previous + current + 1;
}

public sealed class NegatedSequence(INumberSequence source) : INumberSequence
{
    private readonly INumberSequence source = source ?? throw new ArgumentNullException(nameof(source));

    public IEnumerable<BigInteger> Terms() => source.Terms().Select(value => -value);
}

public sealed class DifferenceSequence(INumberSequence minuend, INumberSequence subtrahend) : INumberSequence
{
    private readonly INumberSequence minuend = minuend ?? throw new ArgumentNullException(nameof(minuend));
    private readonly INumberSequence subtrahend = subtrahend ?? throw new ArgumentNullException(nameof(subtrahend));

    public IEnumerable<BigInteger> Terms() =>
        minuend.Terms().Zip(subtrahend.Terms(), (left, right) => left - right);
}

public static class SequenceTraversal
{
    public static void Visit(this INumberSequence sequence, int count, SequenceVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(sequence);
        ArgumentNullException.ThrowIfNull(visitor);
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        foreach (var value in sequence.Terms().Take(count))
            visitor(value);
    }
}
