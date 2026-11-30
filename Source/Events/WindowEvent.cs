using SDL3;

namespace SmashFramework;

public readonly struct WindowEvent : IEvent
{
    public readonly ulong Timestamp { get; }
    public readonly EventType Type { get; }

    public readonly int Data1;
    public readonly int Data2;

    public readonly uint WindowId;

    internal WindowEvent(SDL.Event e)
    {
        Data1 = e.Window.Data1;
        Data2 = e.Window.Data2;

        WindowId = e.Window.WindowID;

        Timestamp = e.Window.Timestamp;

        Type = (EventType)e.Window.Type;
    }
}
