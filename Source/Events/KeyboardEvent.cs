using SDL3;

namespace SmashFramework;

public readonly struct KeyboardEvent : IEvent
{
    public readonly ulong Timestamp { get; }
    public readonly EventType Type { get; }

    public readonly bool Down;
    public readonly Keycode Key;
    public readonly KeyModifier Modifiers;
    public readonly ushort Raw;
    public readonly bool Repeat;
    public readonly SDL.Scancode Scancode;
    public readonly uint KeyboardInstanceId;
    public readonly uint WindowId;

    public KeyboardEvent(SDL.Event e)
    {
        Down = e.Key.Down;
        Key = (Keycode)e.Key.Key;
        Modifiers = (KeyModifier)e.Key.Mod;
        Raw = e.Key.Raw;
        Repeat = e.Key.Repeat;
        Scancode = e.Key.Scancode;
        KeyboardInstanceId = e.Key.Which;
        WindowId = e.Key.WindowID;

        Timestamp = e.Key.Timestamp;
        Type = (EventType)e.Key.Type;
    }
}
