using Godot;

namespace RobotRescue;

/// <summary>The Spark shard: a dull crystal at first, glowing once Home Rock is complete.</summary>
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

    public override void _Ready() => CustomMinimumSize = new Vector2(170, 170);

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
        var texture = Art.SparkShard;
        var side = Mathf.Min(Size.X, Size.Y);
        var full = new Rect2((Size - new Vector2(side, side)) / 2, new Vector2(side, side));

        // The dull crystal is always there. The lit one, with its halo, fades in on top of it.
        DrawTextureRect(Art.SparkCrystal, full, false, new Color(0.26f, 0.31f, 0.4f));
        if (_lit > 0f)
        {
            var pulse = 1f + 0.04f * Mathf.Sin((float)_time * 4f);
            var lit = new Rect2(full.GetCenter() - full.Size * pulse / 2, full.Size * pulse);
            DrawTextureRect(texture, lit, false, new Color(1, 1, 1, _lit));
        }
    }
}
