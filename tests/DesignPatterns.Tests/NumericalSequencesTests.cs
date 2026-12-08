using System.Numerics;
using NumericalSequences;

namespace DesignPatterns.Tests;

public sealed class NumericalSequencesTests
{
    [Fact]
    public void HistoricalRecurrencesAndSubtractionArePreserved()
    {
        var fibonacci = new FibonacciSequence();
        var euler = new EulerSequence();

        Assert.Equal(new BigInteger[] { 0, 1, 1, 2, 3 }, Collect(fibonacci, 5));
        Assert.Equal(new BigInteger[] { 1, 1, 3, 5, 9 }, Collect(euler, 5));
        Assert.Equal(new BigInteger[] { 1, 0, 2, 3, 6 }, Collect(new DifferenceSequence(euler, fibonacci), 5));
        Assert.Equal(new BigInteger[] { -1, -1, -3 }, Collect(new NegatedSequence(euler), 3));
        Assert.Equal(21, Collect(new DifferenceSequence(euler, fibonacci), 21).Count);
    }

    [Fact]
    public void ZeroAndOneUseOnlyTheRequestedTerms()
    {
        Assert.Empty(Collect(new FibonacciSequence(), 0));
        Assert.Equal(BigInteger.Zero, Assert.Single(Collect(new FibonacciSequence(), 1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Collect(new FibonacciSequence(), -1));
        Assert.Throws<ArgumentNullException>(() => new FibonacciSequence().Visit(1, null!));
    }

    [Fact]
    public void TermsBeyondInt64RemainExact()
    {
        var terms = Collect(new FibonacciSequence(), 101);
        Assert.Equal(BigInteger.Parse("354224848179261915075"), terms[100]);
        Assert.Equal(terms[98] + terms[99], terms[100]);
    }

    private static List<BigInteger> Collect(INumberSequence sequence, int count)
    {
        var results = new List<BigInteger>();
        sequence.Visit(count, results.Add);
        return results;
    }
}
