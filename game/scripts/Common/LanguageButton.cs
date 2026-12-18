using Godot;

namespace RobotRescue;

/// <summary>A button that switches between Dutch and English. Its text is the name of the other language.</summary>
public partial class LanguageButton : Button
{
    public override void _Ready() => Pressed += Localization.Switch;
}
