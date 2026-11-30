using System.Runtime.InteropServices;
using SDL3;

namespace SmashFramework;

public readonly struct TextInputEvent : IEvent
{
    public readonly ulong Timestamp { get; }
    public readonly EventType Type { get; }

    public readonly string? Text;
    public readonly uint WindowId;

    public TextInputEvent(SDL.Event e)
    {
        Text = Marshal.PtrToStringUTF8(e.Text.Text);
        WindowId = e.Text.WindowID;

        Timestamp = e.Text.Timestamp;
        Type = (EventType)e.Text.Type;
    }
}
