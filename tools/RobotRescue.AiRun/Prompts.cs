namespace RobotRescue.AiRun;

internal static class Prompts
{
    /// <summary>The tools the player gets. The run itself starts the puzzles and reads the station, so the order is fixed.</summary>
    public static readonly string[] PlayerTools = ["move", "get_grid", "get_hint", "reset_puzzle"];

    public const string System = """
        You are testing a puzzle game called Robot Rescue. You control a small robot called Bolt, shown as @ on a text grid. A puzzle ends either at a gate, shown as >, or at one or more stuck robots, shown as R. You solve a puzzle by walking Bolt onto the gate, or onto every stuck robot.

        The rules:
        - Bolt moves one square at a time. Walls, closed doors and fog (~) block him.
        - Walking into a crate pushes it one square, if the square behind it is free. A wall, a closed door, fog, a gate, another crate and a stuck robot all block a crate.
        - A button is pressed while Bolt or a crate stands on it.
        - A door opens while every button of its channel is pressed, and closes again when one is not.
        - A heavy crate can only be pushed while a button of its channel is pressed. A normal crate on that button does it.
        - While Bolt or a crate stands on a lamp plate (*), the fog on the eight squares around it clears for good.

        Use the move tool to play. Its reply shows the new grid, with a legend and the state of buttons, doors, heavy crates and fog. Think before you push: a crate in a corner cannot come out again, and reset_puzzle starts the puzzle over. get_hint gives the next move of a shortest solution. Use it only when you are truly stuck, because every hint is counted against the puzzle.

        When a reply says the puzzle is solved, stop and answer with one short sentence.
        """;

    public static string FirstMessage(int number, string name, string startReply) =>
        $"Solve puzzle {number}, {name}.\n\n{startReply}";
}
