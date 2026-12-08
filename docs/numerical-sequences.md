# Numerical sequences

[NumberSequence.cs](../src/NumericalSequences/NumberSequence.cs) uses zero-based indices. `Recurrence.Terms()` yields the first two seeds in order and then updates the previous and current terms after each yield.

## Recurrences

`FibonacciSequence` implements

$$
F_0=0,qquad F_1=1,qquad F_{n+2}=F_{n+1}+F_n.
$$

`EulerSequence` retains the name used in the laboratory. The code defines the following additive recurrence with a constant increment.

$$
E_0=1,qquad E_1=1,qquad E_{n+2}=E_{n+1}+E_n+1.
$$

Its first terms are $1,1,3,5,9,15,25$. Let $A_n=E_n+1$. Then $A_0=A_1=2$ and $A_{n+2}=A_{n+1}+A_n$, so $E_n=2F_{n+1}-1$. The type name is historical. The recurrence has different initial values and a different defining rule from those standard quantities. [Euler numbers](https://dlmf.nist.gov/24.2.ii) · [Eulerian numbers](https://dlmf.nist.gov/26.14.ii).

## Operations and enumeration

`NegatedSequence` yields $-S_n$ for each source term $S_n$. `DifferenceSequence` pairs terms in order and yields $X_n-Y_n$. Pairing ends when either source ends. The two recovered implementations used subtraction in a method or type named “Sum.” The modern console app preserves the observed order $E_n-F_n$.

The recurrence sources are lazy and unbounded. `Terms()` returns an `IEnumerable<BigInteger>`, using C# iterator blocks for the recurrences. `Visit(count, visitor)` takes at most `count` terms and calls a `SequenceVisitor` delegate once per yielded term. Zero yields no terms and negative counts are rejected. The delegate callback preserves the original traversal style. The callback itself does not implement an enumerator.

`BigInteger` performs exact integer arithmetic and avoids fixed-width integer overflow. Increasing the number of terms still increases the cost of arithmetic, formatting, and output.

From the repository root, after a Release build, run the following command to reproduce the [five-term transcript](examples/numerical-sequences.txt).

```sh
dotnet run --project src/NumericalSequences -c Release --no-build -- 5
```
