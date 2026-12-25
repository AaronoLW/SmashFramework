using System.Numerics;
using System.Runtime.CompilerServices;
using SDL3;

namespace SmashFramework;

public class Font : IDisposable, IAsset
{
    private readonly Dictionary<string, nint> _preRendered = [];

    private readonly Renderer _renderer;
    internal readonly nint Handle;

    private float _pointSize;
    public float PointSize
    {
        get => _pointSize;
        set => SetFontSize(value);
    }

    public Font(Stream stream, Renderer renderer, float pointSize)
    {
        _renderer = renderer;
        PointSize = pointSize;

        using (stream)
        {
            var io = SDL.IOFromStream(stream);
            Handle = TTF.OpenFontIO(io.Handle, true, pointSize);
        }
    }

    public Font(string filePath, Renderer renderer, float pointSize)
    {
        _renderer = renderer;
        PointSize = pointSize;

        Handle = TTF.OpenFont(filePath, pointSize);
    }

    internal nint GetOrCreateText(Renderer renderer, string text)
    {
        if (_preRendered.TryGetValue(text, out nint alreadyExistingFontSize))
        {
            return alreadyExistingFontSize;
        }

        nint surface = TTF.RenderTextBlended(Handle, text, 0, new SDL.Color { R = 255, G = 255, B = 255, A = 255 });
        nint texture = SDL.CreateTextureFromSurface(renderer.Handle, surface);

        SDL.DestroySurface(surface);

        _preRendered.Add(text, texture);
        return _preRendered[text];
    }

    public Vector2 MeasureString(string text, float scale = 1)
    {
        nint texture = GetOrCreateText(_renderer, text);
        SDL.GetTextureSize(texture, out float width, out float height);
        return new(width * scale, height * scale);
    }

    private bool SetFontSize(float pointSize)
    {
        if (_pointSize == pointSize)
            return false;

        if (TTF.SetFontSize(Handle, pointSize))
        {
            _pointSize = pointSize;
            foreach (nint texture in _preRendered.Values)
            {
                SDL.DestroyTexture(texture);
            }
            _preRendered.Clear();
            return true;
        }

        return false;
    }

    public void Dispose()
    {
        TTF.CloseFont(Handle);
    }
}
