using System.Collections.Immutable;

namespace RobotRescue.Core.Puzzles;

/// <summary>
/// The fixed part of a puzzle: the grid, its walls, buttons, doors, the stuck robots and
/// where Bolt and the crates start. A puzzle is at most 7 by 7 squares.
/// </summary>
/// <remarks>
/// Text layout, one string per row:
/// <c>#</c> wall, <c>.</c> floor, <c>@</c> Bolt, <c>$</c> crate, <c>R</c> stuck robot,
/// <c>1</c>-<c>9</c> button, <c>a</c>-<c>i</c> door, <c>A</c>-<c>I</c> heavy crate.
/// A button, a door and a heavy crate share a channel: 1, a and A are channel 1, 2, b and B
/// are channel 2, and so on.
/// </remarks>
public sealed class PuzzleDefinition
{
    public const int MaxSize = 7;

    private readonly bool[,] _walls;
    private readonly int[,] _buttons;
    private readonly int[,] _doors;

    private PuzzleDefinition(
        int width, int height, bool[,] walls, int[,] buttons, int[,] doors,
        Position boltStart, ImmutableArray<Crate> startCrates, ImmutableArray<Position> robots)
    {
        Width = width;
        Height = height;
        _walls = walls;
        _buttons = buttons;
        _doors = doors;
        BoltStart = boltStart;
        StartCrates = startCrates;
        Robots = robots;
        Doors = [.. AllPositions().Where(p => doors[p.X, p.Y] != 0)];
        StartState = new PuzzleState(boltStart, startCrates, 0);
    }

    public int Width { get; }

    public int Height { get; }

    public Position BoltStart { get; }

    public ImmutableArray<Crate> StartCrates { get; }

    /// <summary>The squares of the stuck robots. The index in this list is the robot's number.</summary>
    public ImmutableArray<Position> Robots { get; }

    /// <summary>The squares with a door.</summary>
    public ImmutableArray<Position> Doors { get; }

    public PuzzleState StartState { get; }

    private IEnumerable<Position> AllPositions()
    {
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                yield return new Position(x, y);
            }
        }
    }

    public int RobotAt(Position position) => Robots.IndexOf(position);

    public bool IsInside(Position p) => p.X >= 0 && p.X < Width && p.Y >= 0 && p.Y < Height;

    /// <summary>True for a wall square and for anything outside the grid.</summary>
    public bool IsWall(Position p) => !IsInside(p) || _walls[p.X, p.Y];

    /// <summary>The channel of the button on this square, or 0 when there is none.</summary>
    public int ButtonChannelAt(Position p) => IsInside(p) ? _buttons[p.X, p.Y] : 0;

    /// <summary>The channel of the door on this square, or 0 when there is none.</summary>
    public int DoorChannelAt(Position p) => IsInside(p) ? _doors[p.X, p.Y] : 0;

    public IEnumerable<Position> ButtonsOfChannel(int channel)
    {
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                if (_buttons[x, y] == channel)
                {
                    yield return new Position(x, y);
                }
            }
        }
    }

    public static PuzzleDefinition Parse(IReadOnlyList<string> rows)
    {
        if (rows.Count == 0)
        {
            throw new ArgumentException("A puzzle needs at least one row.", nameof(rows));
        }

        var width = rows[0].Length;
        var height = rows.Count;
        if (width == 0 || width > MaxSize || height > MaxSize)
        {
            throw new ArgumentException($"A puzzle is at most {MaxSize} by {MaxSize} squares and at least 1 wide.", nameof(rows));
        }

        var walls = new bool[width, height];
        var buttons = new int[width, height];
        var doors = new int[width, height];
        var crates = new List<Crate>();
        var robots = new List<Position>();
        Position? bolt = null;

        for (var y = 0; y < height; y++)
        {
            if (rows[y].Length != width)
            {
                throw new ArgumentException($"Row {y} has {rows[y].Length} squares, expected {width}.", nameof(rows));
            }

            for (var x = 0; x < width; x++)
            {
                var p = new Position(x, y);
                var c = rows[y][x];
                switch (c)
                {
                    case '.':
                        break;
                    case '#':
                        walls[x, y] = true;
                        break;
                    case '@':
                        if (bolt is not null)
                        {
                            throw new ArgumentException("A puzzle has exactly one Bolt.", nameof(rows));
                        }
                        bolt = p;
                        break;
                    case '$':
                        crates.Add(new Crate(p, 0));
                        break;
                    case 'R':
                        robots.Add(p);
                        break;
                    case >= '1' and <= '9':
                        buttons[x, y] = c - '0';
                        break;
                    case >= 'a' and <= 'i':
                        doors[x, y] = c - 'a' + 1;
                        break;
                    case >= 'A' and <= 'I':
                        crates.Add(new Crate(p, c - 'A' + 1));
                        break;
                    default:
                        throw new ArgumentException($"Unknown symbol '{c}' at {x},{y}.", nameof(rows));
                }
            }
        }

        if (bolt is null)
        {
            throw new ArgumentException("A puzzle has exactly one Bolt.", nameof(rows));
        }
        if (robots.Count == 0)
        {
            throw new ArgumentException("A puzzle has at least one stuck robot.", nameof(rows));
        }

        return new PuzzleDefinition(width, height, walls, buttons, doors, bolt.Value, [.. crates], [.. robots]);
    }
}
