using System.Runtime.InteropServices;
using SDL3;

namespace SmashFramework;

public readonly struct DropEvent : IEvent
{
    public readonly ulong Timestamp { get; }
    public readonly EventType Type { get; }

    public readonly string? Data;
    public readonly string? Source;

    public readonly float X;
    public readonly float Y;

    public readonly uint WindowId;

    public DropEvent(SDL.Event e)
    {

        Data = SDL.PointerToString(e.Drop.Data);
        Source = SDL.PointerToString(e.Drop.Source);
        X = e.Drop.X;
        Y = e.Drop.Y;
        WindowId = e.Drop.WindowID;

        Timestamp = e.Common.Timestamp;
        Type = (EventType)e.Common.Type;
    }
}
