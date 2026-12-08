namespace LectureSubscriptions;

public interface ILectureSubscriber
{
    void ReceiveLecture(string message);
}

public sealed class Professor
{
    private readonly List<ILectureSubscriber> subscribers = [];

    public bool Subscribe(ILectureSubscriber subscriber)
    {
        ArgumentNullException.ThrowIfNull(subscriber);
        if (subscribers.Contains(subscriber, ReferenceEqualityComparer.Instance))
            return false;

        subscribers.Add(subscriber);
        return true;
    }

    public bool Unsubscribe(ILectureSubscriber subscriber)
    {
        ArgumentNullException.ThrowIfNull(subscriber);
        int index = subscribers.FindIndex(candidate => ReferenceEquals(candidate, subscriber));
        if (index < 0)
            return false;

        subscribers.RemoveAt(index);
        return true;
    }

    public void DeliverLecture(string message)
    {
        ArgumentNullException.ThrowIfNull(message);
        foreach (var subscriber in subscribers.ToArray())
            subscriber.ReceiveLecture(message);
    }
}

public sealed class Student(TextWriter output) : ILectureSubscriber
{
    private readonly TextWriter output = output ?? throw new ArgumentNullException(nameof(output));

    public void ReceiveLecture(string message) => output.WriteLine(message);
}
