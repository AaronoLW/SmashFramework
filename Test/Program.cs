using SmashFramework;
using SDL3;

internal static class Program
{
    public static void Main(string[] args)
    {
        Smash.Init();

        Window window = new("hi", 800, 600);
        Renderer renderer = new(window);

        bool running = true;
        while (running)
        {
            Input.Update();

            while (Smash.PollEvent(out IEvent? e))
            {
                switch (e)
                {
                    case QuitEvent:
                        running = false;
                        break;
                }
            }

            renderer.Clear(Color.CornflowerBlue);
            renderer.Present();
        }

        Smash.Quit();
    }
}
