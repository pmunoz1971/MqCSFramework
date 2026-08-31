namespace MqCSFramework.Tests;

public class BackoffCalculatorTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    public void CalculateDelay_ZeroOrNegativeAttempt_ReturnsZero(int attempt)
    {
        var delay = BackoffCalculator.CalculateDelay(attempt);
        Assert.Equal(TimeSpan.Zero, delay);
    }

    [Fact]
    public void CalculateDelay_ExponentialProgression_FollowsPowerOfTwo()
    {
        var initial = TimeSpan.FromMilliseconds(100);
        var max = TimeSpan.FromSeconds(10);

        var d1 = BackoffCalculator.CalculateDelay(1, initial, max, backoffFactor: 2.0, jitterRatio: 0.0);
        var d2 = BackoffCalculator.CalculateDelay(2, initial, max, backoffFactor: 2.0, jitterRatio: 0.0);
        var d3 = BackoffCalculator.CalculateDelay(3, initial, max, backoffFactor: 2.0, jitterRatio: 0.0);
        var d4 = BackoffCalculator.CalculateDelay(4, initial, max, backoffFactor: 2.0, jitterRatio: 0.0);

        Assert.Equal(TimeSpan.FromMilliseconds(100), d1);
        Assert.Equal(TimeSpan.FromMilliseconds(200), d2);
        Assert.Equal(TimeSpan.FromMilliseconds(400), d3);
        Assert.Equal(TimeSpan.FromMilliseconds(800), d4);
    }

    [Fact]
    public void CalculateDelay_CappedAtMaxDelay()
    {
        var initial = TimeSpan.FromMilliseconds(500);
        var max = TimeSpan.FromMilliseconds(2000);

        var d10 = BackoffCalculator.CalculateDelay(10, initial, max, jitterRatio: 0.0);
        Assert.Equal(max, d10);
    }

    [Fact]
    public void CalculateDelay_WithJitter_StaysWithinConfiguredBounds()
    {
        var initial = TimeSpan.FromMilliseconds(1000);
        var max = TimeSpan.FromSeconds(10);
        var jitter = 0.2; // +/- 20%
        var rng = new Random(42);

        for (int i = 0; i < 50; i++)
        {
            var delay = BackoffCalculator.CalculateDelay(1, initial, max, jitterRatio: jitter, random: rng);
            Assert.InRange(delay.TotalMilliseconds, 800, 1200);
        }
    }
}
