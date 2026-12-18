using Godot;

namespace RobotRescue;

/// <summary>
/// A story or place picture that fills its area, cropped to keep its proportions. While the picture is not in
/// the game yet (<see cref="Texture"/> is null), it draws a plain placeholder: a glow on a dark sky, no text.
/// </summary>
public partial class PictureView : Control
{
    private Texture2D? _texture;

    public Texture2D? Texture
    {
        get => _texture;
        set
        {
            _texture = value;
            QueueRedraw();
        }
    }

    public override void _Draw()
    {
        var area = new Rect2(Vector2.Zero, Size);
        DrawRect(area, Palette.BgDeep);
        if (_texture is null)
        {
            var c = Size / 2;
            var r = Mathf.Min(Size.X, Size.Y) * 0.18f;
            DrawCircle(c, r * 1.6f, Palette.Spark with { A = 0.25f });
            DrawCircle(c, r, Palette.Spark);
            DrawArc(c, r, 0, Mathf.Tau, 48, Palette.Outline, Mathf.Max(2f, r * 0.05f));
            return;
        }

        // Cover the area: scale until both sides fit, then cut the middle of the picture.
        var picture = _texture.GetSize();
        var scale = Mathf.Max(Size.X / picture.X, Size.Y / picture.Y);
        var source = new Rect2((picture - Size / scale) / 2, Size / scale);
        DrawTextureRectRegion(_texture, area, source);
    }
}
