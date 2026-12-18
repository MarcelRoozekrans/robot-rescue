using RobotRescue.Core.Puzzles;

namespace RobotRescue.Core.Levels;

/// <summary>The things a puzzle can teach, in the order Home Rock introduces them.</summary>
public enum PuzzleElement
{
    Crate,
    Door,
    HeavyCrate,
    FogAndLamp,
    SecondRobot,
}

public static class PuzzleElements
{
    public static IReadOnlySet<PuzzleElement> Of(PuzzleDefinition definition)
    {
        var set = new HashSet<PuzzleElement>();
        if (definition.StartCrates.Length > 0) set.Add(PuzzleElement.Crate);
        if (definition.Doors.Length > 0) set.Add(PuzzleElement.Door);
        if (definition.StartCrates.Any(c => c.IsHeavy)) set.Add(PuzzleElement.HeavyCrate);
        if (definition.Fog.Length > 0 || definition.Lamps.Length > 0) set.Add(PuzzleElement.FogAndLamp);
        if (definition.Robots.Length >= 2) set.Add(PuzzleElement.SecondRobot);
        return set;
    }
}
