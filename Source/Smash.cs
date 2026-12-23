using SDL3;

namespace SmashFramework;

public static class Smash
{
    /// <summary>
    /// Gets the current value of the hight resolution counter.
    /// </summary>
    public static ulong PerformanceCounter => SDL.GetPerformanceCounter();

    /// <summary>
    /// Gets the count per second of the high resolution counter.
    /// </summary>
    public static ulong PerformanceFrequency => SDL.GetPerformanceFrequency();

    public static void Init(params Subsystem[] Subsystems)
    {
        List<SDL.InitFlags> initFlags = [];
        bool initTTF = false;

        foreach (Subsystem Subsystem in Subsystems)
        {
            if (Subsystem == Subsystem.Text)
            {
                initTTF = true;
                continue;
            }

            initFlags.Add(SubsystemToInitFlag(Subsystem));
        }

        SDL.InitFlags flags = 0;

        if (initFlags.Count > 0)
            flags = initFlags.Aggregate((a, b) => a | b);

        if (!SDL.Init(flags))
            throw new Exception($"SDL couldn't initialize: {SDL.GetError()}");

        if (initTTF)
        {
            if (!TTF.Init())
                throw new Exception($"SDL TTF couldn't initialize: {SDL.GetError()}");
        }
    }

    /// <summary>
    /// Updates the stuff that should be updated internally.
    /// Pretty please call this once per frame :3 (or else input won't work)
    /// </summary>
    public static void Update()
    {
        Input.Update();
    }

    /// <summary>
    /// Poll for currently pending events. <br/>
    /// 
    /// The common practice is to fully process the event queue once every frame, usually as a first step before updating the game’s state:
    /// <code>
    /// while (appIsRunning)
    /// { 
    ///    while (Smash.PollEvent(out IEvent? e)) // poll until all events are handled!
    ///    { 
    ///        // decide what to do with this event. 
    ///    }
    ///
    ///    // do other stuff
    /// }
    /// </code>
    /// </summary>
    public static bool PollEvent(out IEvent? e)
    {
        bool result = SDL.PollEvent(out SDL.Event ew);
        e = EventDispatcher.Dispatch(ew);

        if (e != null)
            Input.Event(e);

        return result;
    }

    public static void Quit()
    {
        SDL.Quit();

        while (TTF.WasInit() > 0)
        {
            TTF.Quit();
        }
    }

    private static SDL.InitFlags SubsystemToInitFlag(Subsystem Subsystem)
    {
        return Subsystem switch
        {
            Subsystem.Audio => SDL.InitFlags.Audio,
            Subsystem.Camera => SDL.InitFlags.Camera,
            Subsystem.Events => SDL.InitFlags.Events,
            Subsystem.Gamepad => SDL.InitFlags.Gamepad,
            Subsystem.Haptic => SDL.InitFlags.Haptic,
            Subsystem.Joystick => SDL.InitFlags.Joystick,
            Subsystem.Sensor => SDL.InitFlags.Sensor,
            Subsystem.Video => SDL.InitFlags.Video,
            _ => 0!
        };
    }
}
