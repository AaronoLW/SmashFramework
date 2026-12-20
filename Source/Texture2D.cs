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
        byte[] bytes;
        using (var ms = new MemoryStream())
        {
            stream.CopyTo(ms);
            bytes = ms.ToArray();
        }

        var pin = GCHandle.Alloc(bytes, GCHandleType.Pinned);
        try
        {
            var io = SDL.IOFromConstMem(pin.AddrOfPinnedObject(), (nuint)bytes.Length);
            Handle = Image.LoadTextureIO(renderer.Handle, io, true);
        }
        finally
        {
            pin.Free();
        }

        SDL.GetTextureSize(Handle, out Width, out Height);
        _sourceRectangle = new SDL.FRect { X = 0, Y = 0, W = Width, H = Height };
        stream.Dispose();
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
