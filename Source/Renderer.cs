using System.Numerics;
using SDL3;

namespace SmashFramework;

public class Renderer : IDisposable
{
    /// <summary>
    /// The handle of the SDL renderer
    /// </summary>
    public readonly nint Handle;

    public bool Vsync
    {
        get { SDL.GetRenderVSync(Handle, out int vsync); return Convert.ToBoolean(vsync); }
        set => SDL.SetRenderVSync(Handle, Convert.ToInt32(value));
    }

    public BlendMode BlendMode
    {
        get { SDL.GetRenderDrawBlendMode(Handle, out SDL.BlendMode blendMode); return (BlendMode)blendMode; }
        set => SDL.SetRenderDrawBlendMode(Handle, (SDL.BlendMode)value);
    }

    internal TextEngine _textEngine { get; private set; }

    public Renderer(Window window)
    {
        Handle = SDL.CreateRenderer(window.Handle, "vulkan,opengl,direct3d11,direct3d12,software");
        _textEngine = new(this);
    }

    /// <summary>
    /// Refreshes the internal TextEngine used for text rendering.
    /// This can lower RAM usage if you are drawing a lot of Text.
    /// This should never be called before RenderPresent().
    /// </summary>
    public void RefreshTextEngine()
    {
        _textEngine.Dispose();
        _textEngine = new(this);
    }

    /// <summary>
    /// Clears the screen with the specified color
    /// </summary>
    public void Clear(Color color)
    {
        SDL.SetRenderDrawColor(Handle, color.R, color.G, color.B, 1);
        SDL.RenderClear(Handle);
    }

    #region Texture Rendering

    /// <summary>
    ///Renders a Texture to the screen
    /// </summary>
    public void RenderTexture(Texture2D texture, Vector2 position, Color color, float scale = 1)
    {
        Rectangle dstRect = new(
            position.X,
            position.Y,
            texture.Width * scale,
            texture.Height * scale
        );

        RenderTexture(texture, dstRect, color);
    }

    /// <summary>
    ///Renders a Texture to the screen
    /// </summary>
    public void RenderTexture(Texture2D texture, float x, float y, Color color, float scale = 1)
    {
        Rectangle dstRect = new(
            x,
            y,
            texture.Width * scale,
            texture.Height * scale
        );

        RenderTexture(texture, dstRect, color);
    }

    /// <summary>
    ///Renders a Texture to the screen
    /// </summary>
    public void RenderTexture(Texture2D texture, Vector2 position, Vector2 size, Color color)
    {
        Rectangle dstRect = new(
            position.X,
            position.Y,
            size.X,
            size.Y
        );

        RenderTexture(texture, dstRect, color);
    }

    /// <summary>
    ///Renders a Texture to the screen
    /// </summary>
    public void RenderTexture(Texture2D texture, Vector2 position, float width, float height, Color color)
    {
        Rectangle dstRect = new(
            position.X,
            position.Y,
            width,
            height
        );

        RenderTexture(texture, dstRect, color);
    }

    /// <summary>
    ///Renders a Texture to the screen
    /// </summary>
    public void RenderTexture(Texture2D texture, float x, float y, Vector2 size, Color color)
    {
        Rectangle dstRect = new(
            x,
            y,
            size.X,
            size.Y
        );

        RenderTexture(texture, dstRect, color);
    }

    /// <summary>
    ///Renders a Texture to the screen
    /// </summary>
    public void RenderTexture(Texture2D texture, float x, float y, float width, float height, Color color)
    {
        Rectangle dstRect = new(
            x,
            y,
            width,
            height
        );

        RenderTexture(texture, dstRect, color);
    }

    /// <summary>
    ///Renders a Texture to the screen
    /// </summary>
    public void RenderTexture(Texture2D texture, Rectangle destinationRect, Color color)
    {
        texture.SetModulatedColorIfNeeded(color);
        SDL.RenderTexture(Handle, texture.Handle, texture._sourceRectangle, destinationRect.ToSDLFRect());
    }


    /// <summary>
    ///Renders a Texture to the screen but with rotation
    /// </summary>
    public void RenderTextureRotated(Texture2D texture, Vector2 position, Color color, double angle, float scale = 1)
    {
        SDL.FRect rect = new SDL.FRect
        {
            X = position.X,
            Y = position.Y,
            W = texture.Width * scale,
            H = texture.Height * scale
        };

        texture.SetModulatedColorIfNeeded(color);
        SDL.RenderTextureRotated(Handle, texture.Handle, texture._sourceRectangle, rect, angle, IntPtr.Zero, SDL.FlipMode.None);
    }

    #endregion

    /// <summary>
    /// Renders a line between two points
    /// </summary>
    public void RenderLine(float x1, float y1, float x2, float y2, Color color)
    {
        SDL.SetRenderDrawColor(Handle, color.R, color.G, color.B, color.A);
        SDL.RenderLine(Handle, x1, y1, x2, y2);
    }

    /// <summary>
    /// Renders a line between two points
    /// </summary>
    public void RenderLine(Vector2 startPosition, Vector2 endPosition, Color color)
    {
        SDL.SetRenderDrawColor(Handle, color.R, color.G, color.B, color.A);
        SDL.RenderLine(Handle, startPosition.X, startPosition.Y, endPosition.X, endPosition.Y);
    }

    /// <summary>
    /// Renders a point at the specified position
    /// </summary>
    public void RenderPoint(Vector2 position, Color color)
    {
        SDL.SetRenderDrawColor(Handle, color.R, color.G, color.B, color.A);
        SDL.RenderPoint(Handle, position.X, position.Y);
    }

    /// <summary>
    /// Renders a point at the specified position
    /// </summary>
    public void RenderPoint(float x, float y, Color color)
    {
        SDL.SetRenderDrawColor(Handle, color.R, color.G, color.B, color.A);
        SDL.RenderPoint(Handle, x, y);
    }

    /// <summary>
    /// Renders a non-filled rectangle
    /// </summary>
    public void RenderRectangle(Rectangle rectangle, Color color)
    {
        SDL.SetRenderDrawColor(Handle, color.R, color.G, color.B, color.A);
        SDL.FRect rect = rectangle.ToSDLFRect();

        SDL.RenderRect(Handle, rect);
    }

    /// <summary>
    /// Renders a filled rectangle with the specified color
    /// </summary>
    public void RenderFilledRectangle(Rectangle rectangle, Color color)
    {
        SDL.SetRenderDrawColor(Handle, color.R, color.G, color.B, color.A);

        SDL.FRect rect = rectangle.ToSDLFRect();

        SDL.RenderFillRect(Handle, rect);
    }

    /// <summary>
    /// Renders a string to the screen at the specified position
    /// </summary>
    public void RenderString(Font font, string text, Vector2 position, Color color, float scale = 1)
    {
        nint texture = font.GetOrCreateText(this, text);

        SDL.GetTextureSize(texture, out float width, out float height);

        SDL.SetTextureColorMod(texture, color.R, color.G, color.B);
        SDL.SetTextureAlphaMod(texture, color.A);

        SDL.RenderTexture(Handle, texture, new(), new SDL.FRect { X = position.X, Y = position.Y, W = width * scale, H = height * scale });
    }

    /// <summary>
    /// Renders text to the screen at the specified position without the need of a font.
    /// This should mainly be used for debugging purposes
    /// </summary>
    public void RenderDebugText(Vector2 position, string text, Color color)
    {
        SDL.SetRenderDrawColor(Handle, color.R, color.G, color.B, color.A);
        SDL.RenderDebugText(Handle, position.X, position.Y, text);
    }

    /// <summary>
    /// Renders text to the screen at the specified position without the need of a font.
    /// This should mainly be used for debugging purposes
    /// </summary>
    public void RenderDebugText(float x, float y, string text, Color color)
    {
        SDL.SetRenderDrawColor(Handle, color.R, color.G, color.B, color.A);
        SDL.RenderDebugText(Handle, x, y, text);
    }

    /// <summary>
    /// Renders everything to the screen
    /// </summary>
    public void Present()
    {
        SDL.RenderPresent(Handle);
    }

    public void Dispose()
    {
        _textEngine.Dispose();
        SDL.DestroyRenderer(Handle);
    }
}
