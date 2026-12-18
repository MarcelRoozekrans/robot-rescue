namespace RobotRescue.Core.Puzzles;

/// <summary>
/// The rules of a puzzle as pure functions: a definition, a state and a direction give
/// the next state.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>Bolt moves one square. Walls, the edge of the grid, closed doors and fog block him.</item>
/// <item>Walking into a crate pushes it one square if the square behind it is free: not a wall,
/// a closed door, fog, a gate, another crate, a stuck robot or the edge.</item>
/// <item>A button is pressed while Bolt or any crate stands on it.</item>
/// <item>A door is open while every button of its channel is pressed. A closed door acts as a wall.</item>
/// <item>A heavy crate can only be pushed while at least one button of its channel is pressed.
/// It takes a normal crate on a button to do that.</item>
/// <item>A move that would close a door while Bolt or a crate stands in it does nothing.</item>
/// <item>Walking onto a stuck robot rescues it. Its square is plain floor afterwards.</item>
/// <item>Walking onto a gate solves the puzzle. No robot is rescued.</item>
/// <item>While Bolt or a crate stands on a lamp plate, the fog on the eight squares around it
/// clears, and stays clear after they move away. Only a reset brings it back.</item>
/// </list>
/// </remarks>
public static class PuzzleRules
{
    public static bool IsButtonPressed(PuzzleDefinition definition, PuzzleState state, int channel)
    {
        foreach (var button in definition.ButtonsOfChannel(channel))
        {
            if (state.Bolt == button || state.CrateAt(button) is not null)
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>A door is open when it has a channel and every button of that channel is pressed.</summary>
    public static bool IsDoorOpen(PuzzleDefinition definition, PuzzleState state, Position door)
    {
        var channel = definition.DoorChannelAt(door);
        if (channel == 0)
        {
            return false;
        }

        var any = false;
        foreach (var button in definition.ButtonsOfChannel(channel))
        {
            any = true;
            if (state.Bolt != button && state.CrateAt(button) is null)
            {
                return false;
            }
        }
        return any;
    }

    /// <summary>True when Bolt stands on a gate, or, in a puzzle without a gate, when every stuck robot is rescued.</summary>
    public static bool IsSolved(PuzzleDefinition definition, PuzzleState state) =>
        definition.EndsAtGate
            ? definition.IsGate(state.Bolt)
            : state.RescuedCount == definition.Robots.Length;

    /// <summary>True when the square has fog that is not cleared yet.</summary>
    public static bool IsFoggy(PuzzleDefinition definition, PuzzleState state, Position p)
    {
        var fog = definition.FogAt(p);
        return fog >= 0 && !state.IsFogCleared(fog);
    }

    /// <summary>
    /// True when a lamp plate shows lit: while Bolt or a crate stands on it, and for good once it has cleared
    /// the fog around it. A lamp plate with no fog around it is lit only while something stands on it.
    /// </summary>
    public static bool IsLampLit(PuzzleDefinition definition, PuzzleState state, Position lamp)
    {
        if (!definition.IsLamp(lamp))
        {
            return false;
        }
        if (state.Bolt == lamp || state.CrateAt(lamp) is not null)
        {
            return true;
        }

        var anyFog = false;
        for (var dy = -1; dy <= 1; dy++)
        {
            for (var dx = -1; dx <= 1; dx++)
            {
                var fog = definition.FogAt(new Position(lamp.X + dx, lamp.Y + dy));
                if (fog < 0)
                {
                    continue;
                }
                anyFog = true;
                if (!state.IsFogCleared(fog))
                {
                    return false;
                }
            }
        }
        return anyFog;
    }

    /// <summary>Clears the fog around every lamp plate that Bolt or a crate stands on.</summary>
    public static PuzzleState LightLamps(PuzzleDefinition definition, PuzzleState state)
    {
        var cleared = state.ClearedFogMask;
        foreach (var lamp in definition.Lamps)
        {
            if (state.Bolt != lamp && state.CrateAt(lamp) is null)
            {
                continue;
            }
            for (var dy = -1; dy <= 1; dy++)
            {
                for (var dx = -1; dx <= 1; dx++)
                {
                    var fog = definition.FogAt(new Position(lamp.X + dx, lamp.Y + dy));
                    if (fog >= 0)
                    {
                        cleared |= 1L << fog;
                    }
                }
            }
        }
        return cleared == state.ClearedFogMask
            ? state
            : new PuzzleState(state.Bolt, state.Crates, state.RescuedMask, cleared);
    }

    public static MoveResult TryMove(PuzzleDefinition definition, PuzzleState state, Direction direction)
    {
        var blocked = new MoveResult(state, MoveOutcome.Blocked, false);

        var target = state.Bolt.Step(direction);
        if (!IsWalkable(definition, state, target))
        {
            return blocked;
        }

        var crates = state.Crates;
        var outcome = MoveOutcome.Walked;
        var pushed = state.CrateAt(target);
        if (pushed is { } crate)
        {
            if (crate.IsHeavy && !IsButtonPressed(definition, state, crate.HeavyChannel))
            {
                return blocked;
            }

            var beyond = target.Step(direction);
            if (!IsWalkable(definition, state, beyond)
                || state.CrateAt(beyond) is not null
                || IsStuckRobot(definition, state, beyond)
                || definition.IsGate(beyond))
            {
                return blocked;
            }

            crates = crates.Replace(crate, crate with { Position = beyond });
            outcome = MoveOutcome.Pushed;
        }

        var rescuedMask = state.RescuedMask;
        var rescued = false;
        var robot = definition.RobotAt(target);
        if (robot >= 0 && !state.IsRobotRescued(robot))
        {
            rescuedMask |= 1 << robot;
            rescued = true;
        }

        var next = LightLamps(definition, new PuzzleState(target, crates, rescuedMask, state.ClearedFogMask));
        if (ClosesDoorOnSomething(definition, next))
        {
            return blocked;
        }

        return new MoveResult(next, outcome, rescued, definition.IsGate(target), OpensDoor(definition, state, next));
    }

    private static bool OpensDoor(PuzzleDefinition definition, PuzzleState before, PuzzleState after)
    {
        foreach (var door in definition.Doors)
        {
            if (!IsDoorOpen(definition, before, door) && IsDoorOpen(definition, after, door))
            {
                return true;
            }
        }
        return false;
    }

    private static bool IsWalkable(PuzzleDefinition definition, PuzzleState state, Position p)
    {
        if (definition.IsWall(p) || IsFoggy(definition, state, p))
        {
            return false;
        }
        return definition.DoorChannelAt(p) == 0 || IsDoorOpen(definition, state, p);
    }

    private static bool IsStuckRobot(PuzzleDefinition definition, PuzzleState state, Position p)
    {
        var robot = definition.RobotAt(p);
        return robot >= 0 && !state.IsRobotRescued(robot);
    }

    private static bool ClosesDoorOnSomething(PuzzleDefinition definition, PuzzleState state)
    {
        if (definition.DoorChannelAt(state.Bolt) != 0 && !IsDoorOpen(definition, state, state.Bolt))
        {
            return true;
        }
        foreach (var crate in state.Crates)
        {
            if (definition.DoorChannelAt(crate.Position) != 0 && !IsDoorOpen(definition, state, crate.Position))
            {
                return true;
            }
        }
        return false;
    }
}
