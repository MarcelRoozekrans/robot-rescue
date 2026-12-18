namespace RobotRescue.Core.Station;

/// <summary>The five rooms of the station in the fixed order they open. The keys are for translations.</summary>
public static class StationRooms
{
    public static IReadOnlyList<string> Order { get; } =
        ["landing-pad", "charging-bay", "crew-quarters", "lookout-tower", "repair-bay"];
}
