using NumericalSequences;

int count = 21;
if (args.Length > 1 || (args.Length == 1 && (!int.TryParse(args[0], out count) || count < 0)))
{
    Console.Error.WriteLine("Usage: NumericalSequences [non-negative term count]");
    return 1;
}

new DifferenceSequence(new EulerSequence(), new FibonacciSequence())
    .Visit(count, value => Console.WriteLine(value));
return 0;
