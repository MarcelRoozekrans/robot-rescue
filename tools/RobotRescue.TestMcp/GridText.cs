using System.Text;
using RobotRescue.Core.Puzzles;

namespace RobotRescue.TestMcp;

/// <summary>
/// A puzzle state as plain text that can be read without images: the grid, a legend and the facts
/// the grid cannot show, such as a button that has a crate on it. Only reads the core types.
/// </summary>
public static class GridText
{
    public const string Legend =
        "Legend: # wall, . floor, @ Bolt, $ crate, A-I heavy crate, R stuck robot, > gate, ~ fog, * lamp plate, " +
        "1-9 button, a-i closed door, _ open door. " +
        "Button 1, door a and heavy crate A belong to one channel, and so on for 2 and b and B.";

    public static string Render(PuzzleDefinition definition, PuzzleState state)
    {
        var text = new StringBuilder();
        text.AppendLn($"Grid {definition.Width}x{definition.Height}, x to the right and y downwards, both counted from 0:");
        for (var y = 0; y < definition.Height; y++)
        {
            for (var x = 0; x < definition.Width; x++)
            {
                text.Append(Cell(definition, state, new Position(x, y)));
            }
            text.Append('\n');
        }
        text.AppendLn(Legend);
        text.AppendLn($"Bolt at {At(state.Bolt)}.");
        text.AppendLn($"Crates: {Describe(state.Crates.Select(c => $"{CrateChar(c)} {At(c.Position)}"))}.");
        text.AppendLn(definition.EndsAtGate
            ? $"Goal: reach a gate at {Describe(definition.Gates.Select(At))}."
            : $"Stuck robots: {Describe(StuckRobots(definition, state).Select(At))}.");
        if (!definition.Fog.IsEmpty || !definition.Lamps.IsEmpty)
        {
            text.AppendLn($"Fog: {Describe(definition.Fog.Where(f => PuzzleRules.IsFoggy(definition, state, f)).Select(At))}. " +
                $"Lamp plates: {Describe(definition.Lamps.Select(At))}.");
        }

        foreach (var channel in Channels(definition, state))
        {
            text.AppendLn(ChannelLine(definition, state, channel));
        }
        return text.ToString().TrimEnd();
    }

    private static char Cell(PuzzleDefinition definition, PuzzleState state, Position p)
    {
        if (p == state.Bolt)
        {
            return '@';
        }
        if (state.CrateAt(p) is { } crate)
        {
            return CrateChar(crate);
        }
        var robot = definition.RobotAt(p);
        if (robot >= 0 && !state.IsRobotRescued(robot))
        {
            return 'R';
        }
        if (PuzzleRules.IsFoggy(definition, state, p))
        {
            return '~';
        }
        if (definition.IsGate(p))
        {
            return '>';
        }
        if (definition.IsLamp(p))
        {
            return '*';
        }
        var door = definition.DoorChannelAt(p);
        if (door != 0)
        {
            return PuzzleRules.IsDoorOpen(definition, state, p) ? '_' : (char)('a' + door - 1);
        }
        var button = definition.ButtonChannelAt(p);
        if (button != 0)
        {
            return (char)('0' + button);
        }
        return definition.IsWall(p) ? '#' : '.';
    }

    private static char CrateChar(Crate crate) => crate.IsHeavy ? (char)('A' + crate.HeavyChannel - 1) : '$';

    private static IEnumerable<Position> StuckRobots(PuzzleDefinition definition, PuzzleState state) =>
        definition.Robots.Where((_, i) => !state.IsRobotRescued(i));

    private static IEnumerable<int> Channels(PuzzleDefinition definition, PuzzleState state)
    {
        var channels = new SortedSet<int>(state.Crates.Where(c => c.IsHeavy).Select(c => c.HeavyChannel));
        foreach (var p in Cells(definition))
        {
            channels.Add(definition.ButtonChannelAt(p));
            channels.Add(definition.DoorChannelAt(p));
        }
        channels.Remove(0);
        return channels;
    }

    private static string ChannelLine(PuzzleDefinition definition, PuzzleState state, int channel)
    {
        var buttons = definition.ButtonsOfChannel(channel).Select(At).ToList();
        var doors = Cells(definition).Where(p => definition.DoorChannelAt(p) == channel).ToList();
        var pressed = PuzzleRules.IsButtonPressed(definition, state, channel);
        var heavy = state.Crates.Where(c => c.HeavyChannel == channel).Select(c => At(c.Position)).ToList();

        var parts = new List<string>
        {
            $"buttons {Describe(buttons)} {(pressed ? "pressed" : "not pressed")}",
        };
        if (doors.Count > 0)
        {
            var open = PuzzleRules.IsDoorOpen(definition, state, doors[0]);
            parts.Add($"doors {Describe(doors.Select(At))} {(open ? "open" : "closed")}");
        }
        if (heavy.Count > 0)
        {
            parts.Add($"heavy crates {Describe(heavy)} {(pressed ? "can be pushed" : "cannot be pushed")}");
        }
        return $"Channel {channel}: {string.Join("; ", parts)}.";
    }

    private static IEnumerable<Position> Cells(PuzzleDefinition definition) =>
        Enumerable.Range(0, definition.Height).SelectMany(y => Enumerable.Range(0, definition.Width).Select(x => new Position(x, y)));

    private static string At(Position p) => $"({p.X},{p.Y})";

    private static string Describe(IEnumerable<string> items)
    {
        var list = items.ToList();
        return list.Count == 0 ? "none" : string.Join(", ", list);
    }
}
