using Godot;

namespace RobotRescue;

/// <summary>Spike: proves C# runs on the phone. Every tap raises the counter and flips the background colour.</summary>
public partial class TapCounter : Control
{
    private static readonly Color Light = new("DCE6EE");
    private static readonly Color Green = new("2EC27E");

    private int _taps;
    private Label _counter = null!;
    private ColorRect _background = null!;

    public override void _Ready()
    {
        _counter = GetNode<Label>("Counter");
        _background = GetNode<ColorRect>("Background");
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventScreenTouch { Pressed: true })
        {
            _taps++;
            _counter.Text = _taps.ToString();
            _background.Color = _taps % 2 == 0 ? Light : Green;
        }
    }
}
