namespace CurveCommandEditor.Core;

public sealed class CommandHistory
{
    private readonly Stack<IReadOnlyList<CurveEntry>> previousStates = new();

    public IReadOnlyList<CurveEntry> Curves { get; private set; } = Array.Empty<CurveEntry>();
    public int UndoCount => previousStates.Count;

    public bool Execute(ICurveCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        var edited = Curves.ToList();
        if (!command.Execute(edited))
            return false;

        var snapshot = Array.AsReadOnly(edited.ToArray());
        previousStates.Push(Curves);
        Curves = snapshot;
        return true;
    }

    public bool Undo()
    {
        if (!previousStates.TryPop(out var previous))
            return false;

        Curves = previous;
        return true;
    }
}
