using AutoFixture;
using AutoFixture.AutoMoq;
using TichuCounter.Model.Entity;

namespace TichuCounterTest.TestUtil;

public static class TestModelFactory
{
    private static readonly Fixture AutoFixture = new();

    static TestModelFactory()
    {
        foreach (var behavior in AutoFixture.Behaviors.OfType<ThrowingRecursionBehavior>().ToList())
        {
            AutoFixture.Behaviors.Remove(behavior);
        }

        AutoFixture.Behaviors.Add(new OmitOnRecursionBehavior());
        AutoFixture.Customize(new AutoMoqCustomization { ConfigureMembers = true });
        AutoFixture.Customize<DateTimeOffset>(c => c.FromFactory<DateTime>(dt => new DateTimeOffset(dt, TimeSpan.Zero)));
    }

    public static T Create<T>(Action<T>? initAction = null)
    {
        var result = AutoFixture.Create<T>();
        initAction?.Invoke(result);
        return result;
    }
}
