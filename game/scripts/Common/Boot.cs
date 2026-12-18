using Godot;

namespace RobotRescue;

/// <summary>Autoload: runs once at startup, before the first scene.</summary>
public partial class Boot : Node
{
    public override void _Ready() => Localization.Initialize();
}
