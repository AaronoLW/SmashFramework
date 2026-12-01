using SDL3;

namespace SmashFramework;

public static class EventDispatcher
{
    public static IEvent? Dispatch(SDL.Event e)
    {
        var type = (EventType)e.Type;

        switch (type)
        {
            // ---------- Window ----------
            case
                EventType.WindowShown or
                EventType.WindowHidden or
                EventType.WindowExposed or
                EventType.WindowMoved or
                EventType.WindowResized or
                EventType.WindowPixelSizeChanged or
                EventType.WindowMetalViewResized or
                EventType.WindowMinimized or
                EventType.WindowMaximized or
                EventType.WindowRestored or
                EventType.WindowMouseEnter or
                EventType.WindowMouseLeave or
                EventType.WindowFocusGained or
                EventType.WindowFocusLost or
                EventType.WindowCloseRequested or
                EventType.WindowHitTest or
                EventType.WindowIccProfChanged or
                EventType.WindowDisplayChanged or
                EventType.WindowDisplayScaleChanged or
                EventType.WindowSafeAreaChanged or
                EventType.WindowOccluded or
                EventType.WindowEnterFullscreen or
                EventType.WindowLeaveFullscreen or
                EventType.WindowDestroyed or
                EventType.WindowHdrStateChanged or
                EventType.WindowSettingsChanged:
                return new WindowEvent(e);

            // ---------- Display ----------
            case
                EventType.DisplayOrientation or
                EventType.DisplayAdded or
                EventType.DisplayRemoved or
                EventType.DisplayMoved or
                EventType.DisplayDesktopModeChanged or
                EventType.DisplayCurrentModeChanged or
                EventType.DisplayContentScaleChanged or
                EventType.DisplayUsableBoundsChanged:
                return new DisplayEvent(e);

            // ---------- Keyboard ----------
            case EventType.KeyDown or EventType.KeyUp:
                return new KeyboardEvent(e);

            case EventType.TextEditing:
                return new TextEditingEvent(e);

            case EventType.TextEditingCandidates:
                return null;

            case EventType.TextInput:
                return new TextInputEvent(e);

            case EventType.KeyboardAdded or EventType.KeyboardRemoved:
                return null;

            // ---------- Mouse ----------
            case EventType.MouseMotion:
                return new MouseMotionEvent(e);

            case EventType.MouseButtonDown or EventType.MouseButtonUp:
                return new MouseButtonEvent(e);

            case EventType.MouseWheel:
                return new MouseWheelEvent(e);

            case EventType.MouseAdded or EventType.MouseRemoved:
                return null;

            // ---------- Joystick ----------
            case EventType.JoystickAxisMotion:
                return null;

            case EventType.JoystickBallMotion:
                return null;

            case EventType.JoystickHatMotion:
                return null;

            case EventType.JoystickButtonDown or EventType.JoystickButtonUp:
                return null;

            case
                EventType.JoystickAdded or
                EventType.JoystickRemoved or
                EventType.JoystickUpdateComplete:
                return null;

            case EventType.JoystickBatteryUpdated:
                return null;

            // ---------- Gamepad ----------
            case EventType.GamepadAxisMotion:
                return null;

            case EventType.GamepadButtonDown or EventType.GamepadButtonUp:
                return null;

            case
                EventType.GamepadAdded or
                EventType.GamepadRemoved or
                EventType.GamepadRemapped or
                EventType.GamepadUpdateComplete or
                EventType.GamepadSteamHandleUpdated:
                return null;

            case
                EventType.GamepadTouchpadDown or
                EventType.GamepadTouchpadMotion or
                EventType.GamepadTouchpadUp:
                return null;

            case EventType.GamepadSensorUpdate:
                return null;

            // ---------- Touch (fingers) ----------
            case
                EventType.FingerDown or
                EventType.FingerUp or
                EventType.FingerMotion or
                EventType.FingerCanceled:
                return null;

            // ---------- Pinch gestures ----------
            case
                EventType.PinchBegin or
                EventType.PinchUpdate or
                EventType.PinchEnd:
                return null;

            // ---------- Pen ----------
            case EventType.PenProximityIn or EventType.PenProximityOut:
                return null;

            case EventType.PenDown or EventType.PenUp:
                return null;

            case EventType.PenButtonDown or EventType.PenButtonUp:
                return null;

            case EventType.PenMotion:
                return null;

            case EventType.PenAxis:
                return null;

            // ---------- Drag & drop ----------
            case
                EventType.DropFile or
                EventType.DropText or
                EventType.DropBegin or
                EventType.DropComplete or
                EventType.DropPosition:
                return new DropEvent(e);

            // ---------- Clipboard ----------
            case EventType.ClipboardUpdate:
                return null;

            // ---------- Audio devices ----------
            case
                EventType.AudioDeviceAdded or
                EventType.AudioDeviceRemoved or
                EventType.AudioDeviceFormatChanged:
                return null;

            // ---------- Camera devices ----------
            case
                EventType.CameraDeviceAdded or
                EventType.CameraDeviceRemoved or
                EventType.CameraDeviceApproved or
                EventType.CameraDeviceDenied:
                return null;

            // ---------- Sensor ----------
            case EventType.SensorUpdate:
                return null;

            // ---------- Render ----------
            case
                EventType.RenderTargetsReset or
                EventType.RenderDeviceReset or
                EventType.RenderDeviceLost:
                return null;

            // ---------- Application lifecycle (SDL_CommonEvent / SDL_QuitEvent) ----------
            case EventType.Quit:
                return new QuitEvent(e);

            case
                EventType.Terminating or
                EventType.LowMemory or
                EventType.WillEnterBackground or
                EventType.DidEnterBackground or
                EventType.WillEnterForeground or
                EventType.DidEnterForeground or
                EventType.LocaleChanged or
                EventType.SystemThemeChanged or
                EventType.KeymapChanged:
                return new CommonEvent(e);

            // ---------- User-defined (SDL_EVENT_USER .. SDL_EVENT_LAST) ----------
            case var t when t >= EventType.User:
                return null;

            default:
                return null;
        }

    }
}
