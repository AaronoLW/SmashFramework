using SDL3;
using SmashFramework;

Smash.Init(Subsystem.Text);

Window window = new("SmashFramework example", 800, 600, WindowFlag.Resizable);
Renderer renderer = new(window);

Font font = new(new FileStream("JetBrainsMonoNerdFont-Italic.ttf", FileMode.Open), renderer, 60);

bool running = true;
while (running)
{
    Smash.Update();
    while (Smash.PollEvent(out IEvent? e))
    {
        switch (e)
        {
            case QuitEvent:
                running = false;
                break;

            case DropEvent dropEvent:
                if (dropEvent.Data != null)
                {
                    Console.WriteLine(dropEvent.Data);
                    Console.WriteLine(dropEvent.Source);
                }
                break;

            case WindowEvent windowEvent:
                if (windowEvent.Type == EventType.WindowResized)
                {
                    font.PointSize = (windowEvent.Data1 / 1920.0f) * 100;
                    Console.WriteLine(font.PointSize);
                }
                break;
        }
    }

    renderer.Clear(Color.CornflowerBlue);

    if (Input.IsMiddleMousePressed())
    {
        //Console.WriteLine("jkdjkwa");
    }

    float rectangleWidth = 100;
    float rectangleHeight = 100;

    Rectangle rectangle = new(window.Width / 2 - rectangleWidth / 2, window.Height / 2 - rectangleHeight / 2, rectangleWidth, rectangleHeight);
    renderer.RenderFilledRectangle(rectangle, Color.Red);

    renderer.RenderString(font, "hoii", new(), Color.Red);

    renderer.Present();
}

Smash.Quit();
