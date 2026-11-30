using SDL3;

namespace SmashFramework;

public readonly struct CommonEvent : IEvent
{
    public readonly ulong Timestamp { get; }
    public readonly EventType Type { get; }

    public CommonEvent(SDL.Event e)
    {
        Timestamp = e.Common.Timestamp;
        Type = (EventType)e.Common.Type;
    }
}
