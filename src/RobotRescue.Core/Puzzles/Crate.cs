namespace RobotRescue.Core.Puzzles;

/// <summary>
/// A crate Bolt can push. A normal crate has <see cref="HeavyChannel"/> 0. A heavy
/// crate has the channel of the button that must be pressed before it can be pushed.
/// </summary>
public readonly record struct Crate(Position Position, int HeavyChannel)
{
    public bool IsHeavy => HeavyChannel != 0;
}
