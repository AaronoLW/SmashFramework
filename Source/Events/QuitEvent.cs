using SDL3;

namespace SmashFramework;

public readonly struct QuitEvent : IEvent
{
    public readonly ulong Timestamp { get; }
    public readonly EventType Type { get; }

    public QuitEvent(SDL.Event e)
    {
        Timestamp = e.Quit.Timestamp;
        Type = (EventType)e.Quit.Type;
    }
}
