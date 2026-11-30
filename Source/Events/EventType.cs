namespace SmashFramework;

/// <summary>
/// The types of events that can be delivered.
/// </summary>
public enum EventType : uint
{
    #region Application events

    /// <summary>User-requested quit.</summary>
    Quit = 0x100,

    // These application events have special meaning on iOS and Android,
    // see README-ios.md and README-android.md for details.

    /// <summary>
    /// The application is being terminated by the OS.
    /// </summary>
    /// <remarks>
    /// This event must be handled in a callback set with SDL_AddEventWatch().
    /// Called on iOS in applicationWillTerminate(); called on Android in onDestroy().
    /// </remarks>
    Terminating = 0x101,

    /// <summary>
    /// The application is low on memory, free memory if possible.
    /// </summary>
    /// <remarks>
    /// This event must be handled in a callback set with SDL_AddEventWatch().
    /// Called on iOS in applicationDidReceiveMemoryWarning(); called on Android in onTrimMemory().
    /// </remarks>
    LowMemory = 0x102,

    /// <summary>
    /// The application is about to enter the background.
    /// </summary>
    /// <remarks>
    /// This event must be handled in a callback set with SDL_AddEventWatch().
    /// Called on iOS in applicationWillResignActive(); called on Android in onPause().
    /// </remarks>
    WillEnterBackground = 0x103,

    /// <summary>
    /// The application did enter the background and may not get CPU for some time.
    /// </summary>
    /// <remarks>
    /// This event must be handled in a callback set with SDL_AddEventWatch().
    /// Called on iOS in applicationDidEnterBackground(); called on Android in onPause().
    /// </remarks>
    DidEnterBackground = 0x104,

    /// <summary>
    /// The application is about to enter the foreground.
    /// </summary>
    /// <remarks>
    /// This event must be handled in a callback set with SDL_AddEventWatch().
    /// Called on iOS in applicationWillEnterForeground(); called on Android in onResume().
    /// </remarks>
    WillEnterForeground = 0x105,

    /// <summary>
    /// The application is now interactive.
    /// </summary>
    /// <remarks>
    /// This event must be handled in a callback set with SDL_AddEventWatch().
    /// Called on iOS in applicationDidBecomeActive(); called on Android in onResume().
    /// </remarks>
    DidEnterForeground = 0x106,

    /// <summary>The user's locale preferences have changed.</summary>
    LocaleChanged = 0x107,

    /// <summary>The system theme changed.</summary>
    SystemThemeChanged = 0x108,

    #endregion

    #region Display events

    // 0x150 was SDL_DISPLAYEVENT, reserve the number for sdl2-compat.

    /// <summary>Display orientation has changed to data1.</summary>
    DisplayOrientation = 0x151,

    /// <summary>Display has been added to the system.</summary>
    DisplayAdded = 0x152,

    /// <summary>Display has been removed from the system.</summary>
    DisplayRemoved = 0x153,

    /// <summary>Display has changed position.</summary>
    DisplayMoved = 0x154,

    /// <summary>Display has changed desktop mode.</summary>
    DisplayDesktopModeChanged = 0x155,

    /// <summary>Display has changed current mode.</summary>
    DisplayCurrentModeChanged = 0x156,

    /// <summary>Display has changed content scale.</summary>
    DisplayContentScaleChanged = 0x157,

    /// <summary>Display has changed usable bounds.</summary>
    DisplayUsableBoundsChanged = 0x158,

    #endregion

    #region Window events

    // 0x200 was SDL_WINDOWEVENT, reserve the number for sdl2-compat.
    // 0x201 was SDL_SYSWMEVENT, reserve the number for sdl2-compat.

    /// <summary>Window has been shown.</summary>
    WindowShown = 0x202,

    /// <summary>Window has been hidden.</summary>
    WindowHidden = 0x203,

    /// <summary>
    /// Window has been exposed and should be redrawn, and can be redrawn directly from event watchers for this event.
    /// </summary>
    /// <remarks>data1 is 1 for live-resize expose events, 0 otherwise.</remarks>
    WindowExposed = 0x204,

    /// <summary>Window has been moved to data1, data2.</summary>
    WindowMoved = 0x205,

    /// <summary>Window has been resized to data1 x data2.</summary>
    WindowResized = 0x206,

    /// <summary>The pixel size of the window has changed to data1 x data2.</summary>
    WindowPixelSizeChanged = 0x207,

    /// <summary>The pixel size of a Metal view associated with the window has changed.</summary>
    WindowMetalViewResized = 0x208,

    /// <summary>Window has been minimized.</summary>
    WindowMinimized = 0x209,

    /// <summary>Window has been maximized.</summary>
    WindowMaximized = 0x20A,

    /// <summary>Window has been restored to normal size and position.</summary>
    WindowRestored = 0x20B,

    /// <summary>Window has gained mouse focus.</summary>
    WindowMouseEnter = 0x20C,

    /// <summary>Window has lost mouse focus.</summary>
    WindowMouseLeave = 0x20D,

    /// <summary>Window has gained keyboard focus.</summary>
    WindowFocusGained = 0x20E,

    /// <summary>Window has lost keyboard focus.</summary>
    WindowFocusLost = 0x20F,

    /// <summary>The window manager requests that the window be closed.</summary>
    WindowCloseRequested = 0x210,

    /// <summary>Window had a hit test that wasn't SDL_HITTEST_NORMAL.</summary>
    WindowHitTest = 0x211,

    /// <summary>The window's ICC profile has changed.</summary>
    WindowIccProfChanged = 0x212,

    /// <summary>Window has been moved to display data1.</summary>
    WindowDisplayChanged = 0x213,

    /// <summary>Window display scale has been changed.</summary>
    WindowDisplayScaleChanged = 0x214,

    /// <summary>The window safe area has been changed.</summary>
    WindowSafeAreaChanged = 0x215,

    /// <summary>The window has been occluded.</summary>
    WindowOccluded = 0x216,

    /// <summary>The window has entered fullscreen mode.</summary>
    WindowEnterFullscreen = 0x217,

    /// <summary>The window has left fullscreen mode.</summary>
    WindowLeaveFullscreen = 0x218,

    /// <summary>
    /// The window with the associated ID is being or has been destroyed.
    /// </summary>
    /// <remarks>
    /// If this message is being handled in an event watcher, the window handle is still valid
    /// and can still be used to retrieve any properties associated with the window. Otherwise,
    /// the handle has already been destroyed and all resources associated with it are invalid.
    /// </remarks>
    WindowDestroyed = 0x219,

    /// <summary>Window HDR properties have changed.</summary>
    WindowHdrStateChanged = 0x21A,

    /// <summary>Window settings have changed (on visionOS).</summary>
    WindowSettingsChanged = 0x21B,

    #endregion

    #region Keyboard events

    /// <summary>Key pressed.</summary>
    KeyDown = 0x300,

    /// <summary>Key released.</summary>
    KeyUp = 0x301,

    /// <summary>Keyboard text editing (composition).</summary>
    TextEditing = 0x302,

    /// <summary>Keyboard text input.</summary>
    TextInput = 0x303,

    /// <summary>
    /// Keymap changed due to a system event such as an input language or keyboard layout change.
    /// </summary>
    KeymapChanged = 0x304,

    /// <summary>A new keyboard has been inserted into the system.</summary>
    KeyboardAdded = 0x305,

    /// <summary>A keyboard has been removed.</summary>
    KeyboardRemoved = 0x306,

    /// <summary>Keyboard text editing candidates.</summary>
    TextEditingCandidates = 0x307,

    /// <summary>The on-screen keyboard has been shown.</summary>
    ScreenKeyboardShown = 0x308,

    /// <summary>The on-screen keyboard has been hidden.</summary>
    ScreenKeyboardHidden = 0x309,

    #endregion

    #region Mouse events

    /// <summary>Mouse moved.</summary>
    MouseMotion = 0x400,

    /// <summary>Mouse button pressed.</summary>
    MouseButtonDown = 0x401,

    /// <summary>Mouse button released.</summary>
    MouseButtonUp = 0x402,

    /// <summary>Mouse wheel motion.</summary>
    MouseWheel = 0x403,

    /// <summary>A new mouse has been inserted into the system.</summary>
    MouseAdded = 0x404,

    /// <summary>A mouse has been removed.</summary>
    MouseRemoved = 0x405,

    #endregion

    #region Joystick events

    /// <summary>Joystick axis motion.</summary>
    JoystickAxisMotion = 0x600,

    /// <summary>Joystick trackball motion.</summary>
    JoystickBallMotion = 0x601,

    /// <summary>Joystick hat position change.</summary>
    JoystickHatMotion = 0x602,

    /// <summary>Joystick button pressed.</summary>
    JoystickButtonDown = 0x603,

    /// <summary>Joystick button released.</summary>
    JoystickButtonUp = 0x604,

    /// <summary>A new joystick has been inserted into the system.</summary>
    JoystickAdded = 0x605,

    /// <summary>An opened joystick has been removed.</summary>
    JoystickRemoved = 0x606,

    /// <summary>Joystick battery level change.</summary>
    JoystickBatteryUpdated = 0x607,

    /// <summary>Joystick update is complete.</summary>
    JoystickUpdateComplete = 0x608,

    #endregion

    #region Gamepad events

    /// <summary>Gamepad axis motion.</summary>
    GamepadAxisMotion = 0x650,

    /// <summary>Gamepad button pressed.</summary>
    GamepadButtonDown = 0x651,

    /// <summary>Gamepad button released.</summary>
    GamepadButtonUp = 0x652,

    /// <summary>A new gamepad has been inserted into the system.</summary>
    GamepadAdded = 0x653,

    /// <summary>A gamepad has been removed.</summary>
    GamepadRemoved = 0x654,

    /// <summary>The gamepad mapping was updated.</summary>
    GamepadRemapped = 0x655,

    /// <summary>Gamepad touchpad was touched.</summary>
    GamepadTouchpadDown = 0x656,

    /// <summary>Gamepad touchpad finger was moved.</summary>
    GamepadTouchpadMotion = 0x657,

    /// <summary>Gamepad touchpad finger was lifted.</summary>
    GamepadTouchpadUp = 0x658,

    /// <summary>Gamepad sensor was updated.</summary>
    GamepadSensorUpdate = 0x659,

    /// <summary>Gamepad update is complete.</summary>
    GamepadUpdateComplete = 0x65A,

    /// <summary>Gamepad Steam handle has changed.</summary>
    GamepadSteamHandleUpdated = 0x65B,

    /// <summary>Gamepad capsense was touched.</summary>
    GamepadCapsenseTouch = 0x65C,

    /// <summary>Gamepad capsense was released.</summary>
    GamepadCapsenseRelease = 0x65D,

    #endregion

    #region Touch events

    FingerDown = 0x700,
    FingerUp = 0x701,
    FingerMotion = 0x702,
    FingerCanceled = 0x703,

    #endregion

    #region Pinch events

    /// <summary>Pinch gesture started.</summary>
    PinchBegin = 0x710,

    /// <summary>Pinch gesture updated.</summary>
    PinchUpdate = 0x711,

    /// <summary>Pinch gesture ended.</summary>
    PinchEnd = 0x712,

    #endregion

    // 0x800, 0x801, and 0x802 were the Gesture events from SDL2.
    // Do not reuse these values! sdl2-compat needs them!

    #region Clipboard events

    /// <summary>The clipboard changed.</summary>
    ClipboardUpdate = 0x900,

    #endregion

    #region Drag and drop events

    /// <summary>The system requests a file open.</summary>
    DropFile = 0x1000,

    /// <summary>text/plain drag-and-drop event.</summary>
    DropText = 0x1001,

    /// <summary>A new set of drops is beginning (null filename).</summary>
    DropBegin = 0x1002,

    /// <summary>Current set of drops is now complete (null filename).</summary>
    DropComplete = 0x1003,

    /// <summary>Position while moving over the window.</summary>
    DropPosition = 0x1004,

    #endregion

    #region Audio hotplug events

    /// <summary>A new audio device is available.</summary>
    AudioDeviceAdded = 0x1100,

    /// <summary>An audio device has been removed.</summary>
    AudioDeviceRemoved = 0x1101,

    /// <summary>An audio device's format has been changed by the system.</summary>
    AudioDeviceFormatChanged = 0x1102,

    #endregion

    #region Sensor events

    /// <summary>A sensor was updated.</summary>
    SensorUpdate = 0x1200,

    #endregion

    #region Pressure-sensitive pen events

    /// <summary>Pressure-sensitive pen has become available.</summary>
    PenProximityIn = 0x1300,

    /// <summary>Pressure-sensitive pen has become unavailable.</summary>
    PenProximityOut = 0x1301,

    /// <summary>Pressure-sensitive pen touched drawing surface.</summary>
    PenDown = 0x1302,

    /// <summary>Pressure-sensitive pen stopped touching drawing surface.</summary>
    PenUp = 0x1303,

    /// <summary>Pressure-sensitive pen button pressed.</summary>
    PenButtonDown = 0x1304,

    /// <summary>Pressure-sensitive pen button released.</summary>
    PenButtonUp = 0x1305,

    /// <summary>Pressure-sensitive pen is moving on the tablet.</summary>
    PenMotion = 0x1306,

    /// <summary>Pressure-sensitive pen angle/pressure/etc changed.</summary>
    PenAxis = 0x1307,

    #endregion

    #region Camera hotplug events

    /// <summary>A new camera device is available.</summary>
    CameraDeviceAdded = 0x1400,

    /// <summary>A camera device has been removed.</summary>
    CameraDeviceRemoved = 0x1401,

    /// <summary>A camera device has been approved for use by the user.</summary>
    CameraDeviceApproved = 0x1402,

    /// <summary>A camera device has been denied for use by the user.</summary>
    CameraDeviceDenied = 0x1403,

    #endregion

    #region Notification events

    /// <summary>A user response to a system notification was received.</summary>
    NotificationActionInvoked = 0x1500,

    #endregion

    #region Render events

    /// <summary>The render targets have been reset and their contents need to be updated.</summary>
    RenderTargetsReset = 0x2000,

    /// <summary>The device has been reset and all textures need to be recreated.</summary>
    RenderDeviceReset = 0x2001,

    /// <summary>The device has been lost and can't be recovered.</summary>
    RenderDeviceLost = 0x2002,

    #endregion

    #region Reserved events for private platforms

    Private0 = 0x4000,
    Private1 = 0x4001,
    Private2 = 0x4002,
    Private3 = 0x4003,

    #endregion

    #region Internal events

    /// <summary>Signals the end of an event poll cycle.</summary>
    PollSentinel = 0x7F00,

    #endregion

    /// <summary>
    /// Events <see cref="User"/> through <see cref="Last"/> are for your use,
    /// and should be allocated with SDL_RegisterEvents().
    /// </summary>
    User = 0x8000,
}
