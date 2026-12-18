using System.ComponentModel;
using ModelContextProtocol.Server;

namespace RobotRescue.TestMcp;

/// <summary>
/// The tools an AI tester sees. Each one only forwards to <see cref="TestGame"/>, which uses the core
/// rules. There is nothing about the game in this class.
/// </summary>
[McpServerToolType]
public sealed class RobotRescueTools(TestGame game)
{
    [McpServerTool(Name = "list_puzzles"), Description("Lists the Home Rock puzzles with their number, size and robot, and which robots are rescued.")]
    public string ListPuzzles() => game.ListPuzzles();

    [McpServerTool(Name = "start_puzzle"), Description("Starts a puzzle and returns its grid. Give a number from list_puzzles, or leave it out for the next puzzle of a robot that is not rescued yet.")]
    public string StartPuzzle([Description("Puzzle number, counted from 1. Optional.")] int? number = null) => game.StartPuzzle(number);

    [McpServerTool(Name = "get_grid"), Description("Returns the current grid as text with a legend, the positions of Bolt, crates and stuck robots, and the state of buttons, doors and heavy crates.")]
    public string GetGrid() => game.GetGrid();

    [McpServerTool(Name = "move"), Description("Moves Bolt one square: up, down, left or right. Bolt pushes a crate in front of it when there is room. Returns what happened and the new grid.")]
    public string Move([Description("up, down, left or right")] string direction) => game.Move(direction);

    [McpServerTool(Name = "get_hint"), Description("Returns the free hint: the next move of a shortest solution. It changes nothing.")]
    public string GetHint() => game.Hint();

    [McpServerTool(Name = "reset_puzzle"), Description("Puts the current puzzle back at its start.")]
    public string ResetPuzzle() => game.Reset();

    [McpServerTool(Name = "get_station"), Description("Returns the five station rooms, which are open and with which robot, and whether Home Rock is complete.")]
    public string GetStation() => game.GetStation();
}
