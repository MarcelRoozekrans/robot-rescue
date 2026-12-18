namespace RobotRescue.Core.Puzzles;

/// <summary>A puzzle with a name, for reports and for the list of puzzles of a planet.</summary>
public sealed record NamedPuzzle(string Name, PuzzleDefinition Definition);
