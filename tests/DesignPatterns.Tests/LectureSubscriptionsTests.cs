using LectureSubscriptions;

namespace DesignPatterns.Tests;

public sealed class LectureSubscriptionsTests
{
    [Fact]
    public void SevenStudentsReceiveOneLectureEach()
    {
        using var output = new StringWriter();
        var professor = new Professor();
        for (int index = 0; index < 7; index++)
            Assert.True(professor.Subscribe(new Student(output)));

        professor.DeliverLecture("abcdefghijklmnopqrstuvwxyz");

        Assert.Equal(Enumerable.Repeat("abcdefghijklmnopqrstuvwxyz", 7),
            output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));
    }

    [Fact]
    public void ProfessorsAreIndependentAndDuplicateSubscriptionsAreIgnored()
    {
        var first = new Professor();
        var second = new Professor();
        var messages = new List<string>();
        var student = new Subscriber(messages.Add);

        Assert.True(first.Subscribe(student));
        Assert.False(first.Subscribe(student));
        second.DeliverLecture("Other lecture");
        first.DeliverLecture("First lecture");
        Assert.True(first.Unsubscribe(student));
        Assert.False(first.Unsubscribe(student));
        first.DeliverLecture("Later lecture");

        Assert.Equal("First lecture", Assert.Single(messages));
        Assert.Throws<ArgumentNullException>(() => first.Subscribe(null!));
    }

    [Fact]
    public void SubscriptionChangesDuringDeliveryAffectTheNextLecture()
    {
        var professor = new Professor();
        var messages = new List<string>();
        var listener = new Subscriber(messages.Add);
        professor.Subscribe(new Subscriber(_ => professor.Unsubscribe(listener)));
        professor.Subscribe(listener);

        professor.DeliverLecture("Current lecture");
        professor.DeliverLecture("Next lecture");

        Assert.Equal("Current lecture", Assert.Single(messages));
    }

    private sealed class Subscriber(Action<string> receive) : ILectureSubscriber
    {
        public void ReceiveLecture(string message) => receive(message);
    }
}
