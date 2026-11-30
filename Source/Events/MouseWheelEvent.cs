using SDL3;

namespace SmashFramework;

public readonly struct MouseWheelEvent : IEvent
{
    public readonly ulong Timestamp { get; }
    public readonly EventType Type { get; }

    public readonly MouseWheelDirection Direction;
    public readonly int IntegerX;
    public readonly int IntegerY;
    public readonly float MouseX;
    public readonly float MouseY;
    public readonly uint MouseInstanceId;
    public readonly uint WindowId;

    public MouseWheelEvent(SDL.Event e)
    {
        Direction = (MouseWheelDirection)e.Wheel.Direction;
        IntegerX = e.Wheel.IntegerX;
        IntegerY = e.Wheel.IntegerY;
        MouseX = e.Wheel.MouseX;
        MouseY = e.Wheel.MouseY;
        MouseInstanceId = e.Wheel.Which;
        WindowId = e.Wheel.WindowID;

        Timestamp = e.Wheel.Timestamp;
        Type = (EventType)e.Wheel.Type;
    }
}
