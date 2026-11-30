using System.Runtime.InteropServices;
using SDL3;

namespace SmashFramework;

public readonly struct TextEditingEvent : IEvent
{
    public readonly ulong Timestamp { get; }
    public readonly EventType Type { get; }

    public readonly int Length;
    public readonly int Start;
    public readonly string? Text;
    public readonly uint WindowId;

    public TextEditingEvent(SDL.Event e)
    {
        Length = e.Edit.Length;
        Start = e.Edit.Start;
        Text = Marshal.PtrToStringUTF8(e.Edit.Text);
        WindowId = e.Edit.WindowID;

        Timestamp = e.Edit.Timestamp;
        Type = (EventType)e.Edit.Type;
    }
}
