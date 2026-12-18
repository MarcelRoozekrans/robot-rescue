namespace RobotRescue.Core.Station;

/// <summary>One room of the station. A closed room has no robot.</summary>
public sealed record StationRoom(string Key, bool IsOpen, string? RobotKey);
