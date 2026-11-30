using System.Diagnostics.Tracing;
using System.Numerics;
using SDL3;

namespace SmashFramework;

public static class Input
{
    public static float MouseX { get; private set; }
    public static float MouseY { get; private set; }
    public static Vector2 MousePosition => new(MouseX, MouseY);

    public static float ScrollWheelDelta { get; private set; }

    private static HashSet<Keycode> _previousDownKeys = [];
    private static HashSet<Keycode> _previousPressedKeys = [];

    private static HashSet<Keycode> _downKeys = [];
    private static HashSet<Keycode> _pressedKeys = [];

    private static bool _leftMouseDown;
    private static bool _rightMouseDown;
    private static bool _middleMouseDown;

    private static bool _leftMousePressed;
    private static bool _rightMousePressed;
    private static bool _middleMousePressed;

    internal static void Event(IEvent e)
    {
        _previousDownKeys = _downKeys;
        _previousPressedKeys = _pressedKeys;

        switch (e)
        {
            case KeyboardEvent keyboardEvent:
                if (!keyboardEvent.Repeat)
                {
                    _downKeys.Add(keyboardEvent.Key);
                    _pressedKeys.Add(keyboardEvent.Key);
                }
                else if (!keyboardEvent.Down)
                {
                    _downKeys.Remove(keyboardEvent.Key);
                }
                break;

            case MouseButtonEvent mouseButtonEvent:
                if (mouseButtonEvent.Down)
                {
                    if (mouseButtonEvent.Button == SDL.ButtonLeft)
                    {
                        _leftMousePressed = !_leftMouseDown;
                        _leftMouseDown = true;
                    }

                    if (mouseButtonEvent.Button == SDL.ButtonRight)
                    {
                        _rightMousePressed = !_rightMouseDown;
                        _rightMouseDown = true;
                    }

                    if (mouseButtonEvent.Button == SDL.ButtonMiddle)
                    {
                        _middleMousePressed = !_middleMouseDown;
                        _middleMouseDown = true;
                    }
                }
                else
                {
                    if (mouseButtonEvent.Button == SDL.ButtonLeft)
                        _leftMouseDown = false;

                    if (mouseButtonEvent.Button == SDL.ButtonRight)
                        _rightMouseDown = false;

                    if (mouseButtonEvent.Button == SDL.ButtonMiddle)
                        _middleMouseDown = false;
                }
                break;

            case MouseMotionEvent mouseMotionEvent:
                MouseX = mouseMotionEvent.X;
                MouseY = mouseMotionEvent.Y;
                break;

            case MouseWheelEvent mouseWheelEvent:
                ScrollWheelDelta = mouseWheelEvent.IntegerY;
                break;
        }
    }

    public static void Update()
    {
        _pressedKeys.Clear();
        _leftMousePressed = false;
        _rightMousePressed = false;
        _middleMousePressed = false;
        ScrollWheelDelta = 0;
    }

    public static bool IsKeyDown(Keycode key) => _downKeys.Contains(key);
    public static bool IsKeyPressed(Keycode key) => _pressedKeys.Contains(key);

    public static bool WasKeyDown(Keycode key) => _previousDownKeys.Contains(key);
    public static bool WasKeyPressed(Keycode key) => _previousPressedKeys.Contains(key);

    public static bool IsLeftMouseDown() => _leftMouseDown;
    public static bool IsRightMouseDown() => _rightMouseDown;
    public static bool IsMiddleMouseDown() => _middleMouseDown;

    public static bool IsLeftMousePressed() => _leftMousePressed;
    public static bool IsRightMousePressed() => _rightMousePressed;
    public static bool IsMiddleMousePressed() => _middleMousePressed;
}
