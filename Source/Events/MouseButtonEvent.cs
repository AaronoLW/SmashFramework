using SDL3;

namespace SmashFramework;

public readonly struct MouseButtonEvent : IEvent
{
    public readonly ulong Timestamp { get; }
    public readonly EventType Type { get; }

    public readonly byte Button;
    public readonly byte Clicks;
    public readonly bool Down;
    public readonly uint MouseInstanceId;
    public readonly uint WindowId;
    public readonly float X;
    public readonly float Y;

    public MouseButtonEvent(SDL.Event e)
    {
        Button = e.Button.Button;
        Clicks = e.Button.Clicks;
        Down = e.Button.Down;
        MouseInstanceId = e.Button.Which;
        WindowId = e.Button.WindowID;
        X = e.Button.X;
        Y = e.Button.Y;

        Timestamp = e.Button.Timestamp;
        Type = (EventType)e.Button.Type;
    }
}
