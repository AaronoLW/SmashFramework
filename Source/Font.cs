using System.Numerics;
using SDL3;

namespace SmashFramework;

public class Font : IDisposable, IAsset
{
    public const int BASE_POINT_SIZE = 30;

    private readonly Dictionary<string, nint> _preRendered = [];

    private readonly Renderer _renderer;
    internal readonly nint Handle;

    public Font(Stream stream, Renderer renderer)
    {
        _renderer = renderer;

        using (stream)
        {
            var io = SDL.IOFromStream(stream);
            Handle = TTF.OpenFontIO(io.Handle, true, BASE_POINT_SIZE);
        }
    }

    public Font(string filePath, Renderer renderer)
    {
        _renderer = renderer;

        Handle = TTF.OpenFont(filePath, BASE_POINT_SIZE);
    }

    internal nint GetOrCreateText(Renderer renderer, string text)
    {
        if (_preRendered.TryGetValue(text, out nint alreadyExistingFontSize))
        {
            return alreadyExistingFontSize;
        }

        nint surface = TTF.RenderTextBlended(Handle, text, 0, new SDL.Color { R = 255, G = 255, B = 255, A = 255 });
        nint texture = SDL.CreateTextureFromSurface(renderer.Handle, surface);

        _preRendered.Add(text, texture);
        return _preRendered[text];
    }

    public Vector2 MeasureString(string text, float scale = 1)
    {
        nint texture = GetOrCreateText(_renderer, text);
        SDL.GetTextureSize(texture, out float width, out float height);
        return new(width * scale, height * scale);
    }

    public void Dispose()
    {
        TTF.CloseFont(Handle);
    }
}
