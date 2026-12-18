namespace RobotRescue.Core.Puzzles;

/// <summary>A square on the grid. X grows to the right and Y grows downwards.</summary>
public readonly record struct Position(int X, int Y)
{
    public Position Step(Direction direction) => direction switch
    {
        Direction.Up => new Position(X, Y - 1),
        Direction.Down => new Position(X, Y + 1),
        Direction.Left => new Position(X - 1, Y),
        Direction.Right => new Position(X + 1, Y),
        _ => throw new ArgumentOutOfRangeException(nameof(direction)),
    };
}
