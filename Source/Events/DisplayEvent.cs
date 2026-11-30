using SDL3;

namespace SmashFramework;

public readonly struct DisplayEvent : IEvent
{
    public readonly ulong Timestamp { get; }
    public readonly EventType Type { get; }

    public readonly int Data1;
    public readonly int Data2;

    public readonly uint DisplayId;

    public DisplayEvent(SDL.Event e)
    {
        Timestamp = e.Common.Timestamp;
        Type = (EventType)e.Common.Type;

        Data1 = e.Display.Data1;
        Data2 = e.Display.Data2;
        DisplayId = e.Display.DisplayID;
    }
}
