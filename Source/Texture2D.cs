using System.Numerics;
using System.Runtime.InteropServices;
using SDL3;

namespace SmashFramework;

public class Texture2D : IDisposable, IAsset
{
    public readonly float Width;
    public readonly float Height;
    public Vector2 Size => new(Width, Height);

    public readonly nint Handle;

    internal readonly SDL.FRect _sourceRectangle;
    public Rectangle SourceRectangle => new(_sourceRectangle);

    public BlendMode BlendMode
    {
        get { SDL.GetTextureBlendMode(Handle, out SDL.BlendMode blendMode); return (BlendMode)blendMode; }
        set => SDL.SetTextureBlendMode(Handle, (SDL.BlendMode)value);
    }

    public ScaleMode ScaleMode
    {
        get { SDL.GetTextureScaleMode(Handle, out SDL.ScaleMode scaleMode); return (ScaleMode)scaleMode; }
        set => SDL.SetTextureScaleMode(Handle, (SDL.ScaleMode)value);
    }

    internal Color _modulatedColor;

    public Texture2D(nint textureHandle)
    {
        Handle = textureHandle;
        SDL.GetTextureSize(Handle, out Width, out Height);
        _sourceRectangle = new SDL.FRect { X = 0, Y = 0, W = Width, H = Height };
    }

    public Texture2D(string filePath, Renderer renderer)
    : this(new FileStream(filePath, FileMode.Open), renderer) { }

    public Texture2D(Stream stream, Renderer renderer)
    {
        using (stream)
        using (var io = SDL.IOFromStream(stream))
        {
            Handle = Image.LoadTextureIO(renderer.Handle, io.Handle, false);
        }

        SDL.GetTextureSize(Handle, out Width, out Height);
        _sourceRectangle = new SDL.FRect { X = 0, Y = 0, W = Width, H = Height };
    }

    internal Texture2D(nint textureHandle, Rectangle sourceRectangle)
    {
        Handle = textureHandle;
        Width = sourceRectangle.Width;
        Height = sourceRectangle.Height;
        _sourceRectangle = sourceRectangle.ToSDLFRect();
    }

    internal void SetModulatedColorIfNeeded(Color color)
    {
        if (_modulatedColor.R != color.R ||
            _modulatedColor.G != color.G ||
            _modulatedColor.B != color.B ||
            _modulatedColor.A != color.A)
        {
            SDL.SetTextureColorMod(Handle, color.R, color.G, color.B);
            SDL.SetTextureAlphaMod(Handle, color.A);
            _modulatedColor = color;
        }
    }

    public void Dispose()
    {
        SDL.DestroyTexture(Handle);
    }
}
