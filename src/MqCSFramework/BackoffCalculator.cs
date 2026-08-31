namespace MqCSFramework;

/// <summary>
/// Pure mathematical calculator for exponential backoff and jitter strategies.
/// Free of side-effects to enable deterministic unit testing and robust retry schedules.
/// </summary>
public static class BackoffCalculator
{
    public static readonly TimeSpan DefaultInitialDelay = TimeSpan.FromMilliseconds(200);
    public static readonly TimeSpan DefaultMaxDelay = TimeSpan.FromSeconds(30);
    public const double DefaultBackoffFactor = 2.0;

    /// <summary>
    /// Calculates exponential backoff delay with optional jitter for a given retry attempt.
    /// </summary>
    /// <param name="retryAttempt">1-based retry attempt number (1, 2, 3, ...).</param>
    /// <param name="initialDelay">Base initial delay for the first retry attempt.</param>
    /// <param name="maxDelay">Upper ceiling for the calculated delay.</param>
    /// <param name="backoffFactor">Multiplier per attempt (default 2.0).</param>
    /// <param name="jitterRatio">Fraction of jitter to apply between 0.0 and 1.0 (e.g. 0.2 for +/-20%). Default 0.0 (no jitter).</param>
    /// <param name="random">Optional Random instance for deterministic test seeding.</param>
    public static TimeSpan CalculateDelay(
        int retryAttempt,
        TimeSpan? initialDelay = null,
        TimeSpan? maxDelay = null,
        double backoffFactor = DefaultBackoffFactor,
        double jitterRatio = 0.0,
        Random? random = null)
    {
        if (retryAttempt <= 0)
        {
            return TimeSpan.Zero;
        }

        var baseDelay = initialDelay ?? DefaultInitialDelay;
        var ceiling = maxDelay ?? DefaultMaxDelay;

        if (baseDelay <= TimeSpan.Zero)
        {
            return TimeSpan.Zero;
        }

        // Calculate base exponential delay: initialDelay * factor^(attempt - 1)
        var multiplier = Math.Pow(backoffFactor, Math.Max(0, retryAttempt - 1));
        var rawMillis = baseDelay.TotalMilliseconds * multiplier;

        if (double.IsInfinity(rawMillis) || rawMillis > ceiling.TotalMilliseconds)
        {
            rawMillis = ceiling.TotalMilliseconds;
        }

        // Apply deterministic or randomized jitter if requested
        if (jitterRatio > 0.0)
        {
            jitterRatio = Math.Clamp(jitterRatio, 0.0, 1.0);
            var rng = random ?? Random.Shared;
            var jitterOffset = (rng.NextDouble() * 2.0 - 1.0) * jitterRatio; // [-jitterRatio, +jitterRatio]
            rawMillis = Math.Max(0, rawMillis * (1.0 + jitterOffset));
        }

        var finalMillis = Math.Min(rawMillis, ceiling.TotalMilliseconds);
        return TimeSpan.FromMilliseconds(finalMillis);
    }
}
