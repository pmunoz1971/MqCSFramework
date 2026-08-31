namespace MqCSFramework.Tests;

public class RpcDeadlineEvaluationTests
{
    private class VirtualTimeProvider : TimeProvider
    {
        private DateTimeOffset _currentTime;

        public VirtualTimeProvider(DateTimeOffset initialTime)
        {
            _currentTime = initialTime;
        }

        public override DateTimeOffset GetUtcNow() => _currentTime;

        public void Advance(TimeSpan duration)
        {
            _currentTime = _currentTime.Add(duration);
        }
    }

    [Fact]
    public void DeadlineEvaluation_FutureDeadline_CalculatesPositiveRemainingTime()
    {
        var initialTime = new DateTimeOffset(2026, 8, 27, 10, 0, 0, TimeSpan.Zero);
        var clock = new VirtualTimeProvider(initialTime);

        var timeout = TimeSpan.FromSeconds(5);
        var deadline = clock.GetUtcNow() + timeout;

        // Virtual time at start
        var remaining = deadline - clock.GetUtcNow();
        Assert.Equal(TimeSpan.FromSeconds(5), remaining);

        // Advance virtual time by 3 seconds
        clock.Advance(TimeSpan.FromSeconds(3));
        remaining = deadline - clock.GetUtcNow();
        Assert.Equal(TimeSpan.FromSeconds(2), remaining);

        // Advance past deadline
        clock.Advance(TimeSpan.FromSeconds(3));
        remaining = deadline - clock.GetUtcNow();
        Assert.True(remaining <= TimeSpan.Zero);
    }
}
