using Godot;

namespace RobotRescue;

/// <summary>The Spark shard: dull at first, glowing once Home Rock is complete.</summary>
public partial class ShardView : Control
{
    private float _lit;
    private double _time;

    /// <summary>0 = dull, 1 = lit.</summary>
    public float Lit
    {
        get => _lit;
        set
        {
            _lit = value;
            QueueRedraw();
        }
    }

    public override void _Ready() => CustomMinimumSize = new Vector2(140, 140);

    public override void _Process(double delta)
    {
        if (_lit > 0f)
        {
            _time += delta;
            QueueRedraw();
        }
    }

    public override void _Draw()
    {
        var c = Size / 2;
        var r = Mathf.Min(Size.X, Size.Y) * 0.32f;
        if (_lit > 0f)
        {
            var glow = r * (1.5f + 0.15f * Mathf.Sin((float)_time * 4f)) * _lit;
            DrawCircle(c, glow, new Color(Palette.Spark, 0.25f * _lit));
            DrawCircle(c, glow * 0.7f, new Color(Palette.Spark, 0.35f * _lit));
        }
        Vector2[] shard = [c + new Vector2(0, -r * 1.2f), c + new Vector2(r * 0.8f, 0), c + new Vector2(0, r * 1.2f), c + new Vector2(-r * 0.8f, 0)];
        DrawColoredPolygon(shard, Palette.BgDeep.Lerp(Palette.Spark, _lit));
        DrawPolyline([.. shard, shard[0]], Palette.Outline, 5f);
        DrawLine(c + new Vector2(-r * 0.2f, -r * 0.5f), c + new Vector2(r * 0.1f, -r * 0.2f), Palette.BgBase, 4f);
    }
}
