using Godot;
using RobotRescue.Core.Faces;

namespace RobotRescue;

/// <summary>Bolt standing at the station, with the face the core picks for the station.</summary>
public partial class BoltPortrait : Control
{
    private BoltFace _face = BoltFace.Happy;

    public BoltFace Face
    {
        get => _face;
        set
        {
            _face = value;
            QueueRedraw();
        }
    }

    public override void _Draw() =>
        RobotArt.Draw(this, Size / 2, Mathf.Min(Size.X, Size.Y), "bolt", face: _face);
}
