namespace SmashFramework;

public interface IEvent
{
    public ulong Timestamp { get; }
    public EventType Type { get; }
}
