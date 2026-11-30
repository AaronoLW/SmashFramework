using SDL3;

namespace SmashFramework;

public readonly struct MouseMotionEvent : IEvent
{
    public readonly ulong Timestamp { get; }
    public readonly EventType Type { get; }

    public readonly SDL.MouseButtonFlags State;
    public readonly uint MouseInstanceId;
    public readonly uint WindowId;
    public readonly float X;
    public readonly float Y;
    public readonly float XRelative;
    public readonly float YRelative;

    public MouseMotionEvent(SDL.Event e)
    {
        State = e.Motion.State;
        MouseInstanceId = e.Motion.Which;
        WindowId = e.Motion.WindowID;
        X = e.Motion.X;
        Y = e.Motion.Y;
        XRelative = e.Motion.XRel;
        YRelative = e.Motion.YRel;

        Timestamp = e.Motion.Timestamp;
        Type = (EventType)e.Motion.Type;
    }
}
