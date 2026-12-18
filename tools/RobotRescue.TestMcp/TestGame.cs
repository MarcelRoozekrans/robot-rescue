using System.Text;
using RobotRescue.Core.Levels;
using RobotRescue.Core.Puzzles;
using RobotRescue.Core.Solver;
using RobotRescue.Core.Station;

namespace RobotRescue.TestMcp;

/// <summary>
/// One play session without the game screens: the current puzzle and the station, driven by the same
/// core rules as the app. It has no rules of its own. A solved puzzle that is the last one of its robot
/// rescues that robot in the station, exactly as the puzzle screen does. Every method returns text and
/// reports a wrong request as text that starts with "Error", so a tester can read it and carry on.
/// </summary>
public sealed class TestGame
{
    private readonly object _lock = new();
    private readonly IReadOnlyList<NamedPuzzle> _puzzles;
    private HomeStation _station = new();
    private PuzzleGame? _game;
    private int _index = -1;

    public TestGame()
        : this(HomeRockPuzzles.All)
    {
    }

    public TestGame(IReadOnlyList<NamedPuzzle> puzzles) => _puzzles = puzzles;

    /// <summary>The puzzle being played, or null before one is started. Exposed so tests can compare with the core.</summary>
    public PuzzleGame? Game
    {
        get
        {
            lock (_lock)
            {
                return _game;
            }
        }
    }

    public string ListPuzzles()
    {
        lock (_lock)
        {
            var text = new StringBuilder();
            for (var i = 0; i < _puzzles.Count; i++)
            {
                var p = _puzzles[i];
                var rescued = _station.RescuedRobots.Contains(p.RobotKey) ? "rescued" : "not rescued";
                text.AppendLn($"{i + 1}. {p.Name}: {p.Definition.Width}x{p.Definition.Height}, robot {p.RobotKey} ({rescued})" +
                    (HomeRockProgress.RescuesRobot(_puzzles, i) ? ", rescues its robot when solved" : ""));
            }
            return text.ToString().TrimEnd();
        }
    }

    /// <summary>Starts puzzle <paramref name="number"/> (counted from 1), or the next puzzle of a robot that is not rescued yet.</summary>
    public string StartPuzzle(int? number = null)
    {
        lock (_lock)
        {
            var index = number is { } n ? n - 1 : DefaultIndex();
            if (number is null && index < 0)
            {
                return "Error: every robot is rescued, so there is no next puzzle. Pass a puzzle number to play one again.";
            }
            if (index < 0 || index >= _puzzles.Count)
            {
                return $"Error: there is no puzzle {number}. Puzzles are numbered 1 to {_puzzles.Count}; use list_puzzles.";
            }

            _index = index;
            _game = new PuzzleGame(_puzzles[index].Definition);
            return $"Started puzzle {index + 1} of {_puzzles.Count}: {_puzzles[index].Name}, robot {_puzzles[index].RobotKey}.\n{GridText.Render(_game.Definition, _game.State)}";
        }
    }

    /// <summary>
    /// Without a number: the puzzle after one that was just solved for a robot with more to do, as the puzzle
    /// screen goes on, and otherwise the first puzzle of the next robot that is not rescued.
    /// </summary>
    private int DefaultIndex() =>
        _game is { IsSolved: true } && !HomeRockProgress.RescuesRobot(_puzzles, _index)
            ? _index + 1
            : HomeRockProgress.NextPuzzleIndex(_puzzles, _station.RescuedRobots);

    public string GetGrid()
    {
        lock (_lock)
        {
            return _game is null ? NotStarted : GridText.Render(_game.Definition, _game.State);
        }
    }

    public string Move(string direction)
    {
        lock (_lock)
        {
            if (_game is null)
            {
                return NotStarted;
            }
            if (!TryParse(direction, out var dir))
            {
                return $"Error: \"{direction}\" is not a direction. Use up, down, left or right.";
            }
            if (_game.IsSolved)
            {
                return "Error: this puzzle is solved. Use start_puzzle for the next one or reset_puzzle to play it again.";
            }

            var result = _game.Move(dir);
            var text = new StringBuilder();
            text.AppendLn(result.Outcome switch
            {
                MoveOutcome.Blocked => $"Moved {dir.ToString().ToLowerInvariant()}: blocked, nothing changed.",
                MoveOutcome.Pushed => $"Moved {dir.ToString().ToLowerInvariant()}: Bolt walked and pushed a crate.",
                _ => $"Moved {dir.ToString().ToLowerInvariant()}: Bolt walked one square.",
            });

            if (result.ReachedGate)
            {
                text.AppendLn("Bolt reached the gate.");
            }
            if (result.RescuedRobot)
            {
                text.AppendLn("Bolt reached a stuck robot.");
            }
            if (_game.IsSolved)
            {
                text.AppendLn(Solved());
            }
            else if (PuzzleHints.Next(_game.Definition, _game.State).Status == HintStatus.Stuck)
            {
                text.AppendLn("No move leads to a solution from here. Use reset_puzzle.");
            }
            text.Append(GridText.Render(_game.Definition, _game.State));
            return text.ToString();
        }
    }

    public string Hint()
    {
        lock (_lock)
        {
            if (_game is null)
            {
                return NotStarted;
            }
            var hint = PuzzleHints.Next(_game.Definition, _game.State);
            return hint.Status switch
            {
                HintStatus.Move => $"Hint: move {hint.Move.ToString()!.ToLowerInvariant()}.",
                HintStatus.AlreadySolved => "The puzzle is already solved.",
                _ => "No move leads to a solution from here. Use reset_puzzle.",
            };
        }
    }

    public string Reset()
    {
        lock (_lock)
        {
            if (_game is null)
            {
                return NotStarted;
            }
            _game.Reset();
            return $"Puzzle {_index + 1} is back at its start.\n{GridText.Render(_game.Definition, _game.State)}";
        }
    }

    public string GetStation()
    {
        lock (_lock)
        {
            var text = new StringBuilder();
            var rooms = _station.Rooms;
            for (var i = 0; i < rooms.Count; i++)
            {
                text.AppendLn(rooms[i].IsOpen
                    ? $"{i + 1}. {rooms[i].Key}: open, robot {rooms[i].RobotKey}"
                    : $"{i + 1}. {rooms[i].Key}: closed");
            }
            text.AppendLn($"Rescued robots: {(_station.RescuedRobots.Count == 0 ? "none" : string.Join(", ", _station.RescuedRobots))}.");
            text.Append($"Home Rock complete: {(_station.IsComplete ? "yes" : "no")}.");
            return text.ToString();
        }
    }

    private const string NotStarted = "Error: no puzzle is started. Use start_puzzle first.";

    private string Solved()
    {
        var puzzle = _puzzles[_index];
        if (!HomeRockProgress.RescuesRobot(_puzzles, _index))
        {
            return $"Puzzle solved. Puzzle {_index + 2} is the next one for robot {puzzle.RobotKey}; use start_puzzle.";
        }

        var rescue = _station.Rescue(puzzle.RobotKey);
        return rescue.Outcome switch
        {
            RescueOutcome.RoomOpened => $"Puzzle solved. Robot {puzzle.RobotKey} is rescued and room {rescue.RoomKey} opened." +
                (rescue.CompletedHomeRock ? " All five robots are rescued: Home Rock is complete." : ""),
            RescueOutcome.AlreadyRescued => $"Puzzle solved. Robot {puzzle.RobotKey} was already rescued.",
            _ => "Puzzle solved. The station is full.",
        };
    }

    private static bool TryParse(string text, out Direction direction)
    {
        switch (text.Trim().ToLowerInvariant())
        {
            case "up":
                direction = Direction.Up;
                return true;
            case "down":
                direction = Direction.Down;
                return true;
            case "left":
                direction = Direction.Left;
                return true;
            case "right":
                direction = Direction.Right;
                return true;
            default:
                direction = default;
                return false;
        }
    }
}
