namespace MqCSFramework;

/// <summary>
/// Abstraction for generating unique message and correlation identifiers.
/// Allows pure deterministic testing without unmockable Guid.NewGuid() calls.
/// </summary>
public interface IIdGenerator
{
    string NewId();
}

/// <summary>
/// Default system ID generator producing 32-character hexadecimal GUID strings (format "N").
/// </summary>
public sealed class SystemIdGenerator : IIdGenerator
{
    public static readonly SystemIdGenerator Instance = new();

    public string NewId() => Guid.NewGuid().ToString("N");
}
