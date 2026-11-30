namespace SmashFramework;

[Flags]
public enum KeyModifier : ushort
{
    None = 0,
    LeftShift = 1,
    RightShift = 2,
    Level5 = 4,
    LeftCtrl = 0x40,
    RightCtrl = 0x80,
    LeftAlt = 0x100,
    RightAlt = 0x200,
    LeftGUI = 0x400,
    RightGUI = 0x800,
    Num = 0x1000,
    Capslock = 0x2000,
    Mode = 0x4000,
    Scroll = 0x8000,
    Ctrl = 0xC0,
    Shift = 3,
    Alt = 0x300,
    GUI = 0xC00
}
