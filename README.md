# Robot Rescue

A small mobile puzzle game (working name) built with Godot 4.8 and C#. You captain a little rescue station, and with your robot Bolt you rescue lost robots on tiny planets by solving short grid puzzles. No weapons, no fighting.

Phase 1 is Home Rock: the first planet, playable from the first to the last robot on an Android phone.

## Where things are

- `docs/specs/`: what we build and how we know it is done.
- `docs/adr/`: decisions and why we made them.
- `art/style-pack/`: the art style, its reference image and the asset log.
- Work is tracked in the [Phase 1: Home Rock milestone](https://github.com/MarcelRoozekrans/robot-rescue/milestone/1). Issues run lowest number first.

## Layout

```
RobotRescue.sln                   solution for the library, the tests, the test tools and the game project
src/RobotRescue.Core/             game rules in plain .NET 10, no reference to Godot
tools/RobotRescue.TestMcp/        an MCP server that lets an AI agent play Home Rock without the game screens
tools/RobotRescue.AiRun/          one command that lets Claude play Home Rock and writes a report, by hand only
tests/RobotRescue.Core.Tests/     xUnit tests for the core library
tests/RobotRescue.TestMcp.Tests/  tests for the MCP server
tests/RobotRescue.AiRun.Tests/    tests for the AI run, without any API call
game/                             the Godot 4.8 C# project: scenes, scripts and the Android export preset
docs/                             specs, decisions and the Android export steps
art/style-pack/                   the art style and the asset log
scripts/                          setup scripts
```

Game rules live in `src/RobotRescue.Core` and never in Godot scripts. The Godot project references the core library; the core library never references Godot, and a test checks that.

## Run the tests

```powershell
dotnet test RobotRescue.sln
```

This needs only the .NET 10 SDK (`global.json` pins it to 10.x). Godot is not needed to run the tests. The same command runs in CI on every pull request and on pushes to `main`.

## Puzzle files

Home Rock puzzles are JSON files in `src/RobotRescue.Core/Levels/HomeRock/`, numbered in play order and embedded in the core assembly. A file has a `name`, a `robot` key, optional `needs` and `rows` of text:

`#` wall, `.` floor, `@` Bolt, `$` crate, `R` stuck robot, `>` gate, `~` fog, `*` lamp plate, `1`-`9` button, `a`-`i` door, `A`-`I` heavy crate. A button, a door and a heavy crate with the same number or letter position (1, a, A) work together. Fog blocks Bolt and crates until Bolt or a crate stands on a lamp plate next to it.

Home Rock has ten puzzles in five pairs, one pair per robot. The first puzzle of a pair ends at a gate, the second at its robot, and the robot is rescued when that one is solved. `needs` lists what a puzzle cannot be solved without: `push`, `door`, `heavy` or `lamp`. The tests check every file: it parses, is solvable, fits in 7 by 7, needs at most 15 moves, adds at most one element no earlier puzzle had, and cannot be solved without what it needs.

## Test interface

`tools/RobotRescue.TestMcp` is an [MCP](https://modelcontextprotocol.io) server over stdio. It plays Home Rock through the core rules, with no game screens, so an AI agent or a script can test the game. It is not part of the app that goes to the phone. It has no rules of its own: every tool calls `RobotRescue.Core`, and the tests compare it with the core.

```powershell
dotnet run --project tools/RobotRescue.TestMcp
```

To add it to an MCP client, point the client at that command, for example in a `.mcp.json` file:

```json
{
  "mcpServers": {
    "robot-rescue": {
      "command": "dotnet",
      "args": ["run", "--project", "tools/RobotRescue.TestMcp"]
    }
  }
}
```

Tools:

| Tool | What it does |
|------|--------------|
| `list_puzzles` | Lists the puzzles with their number, size and robot, and which robots are rescued |
| `start_puzzle` | Starts puzzle `number`, or the next puzzle when no number is given |
| `get_grid` | The current grid as text with a legend, the positions of Bolt, crates and stuck robots or the gate, the fog left, and the state of buttons, doors and heavy crates |
| `move` | Moves Bolt `up`, `down`, `left` or `right` and returns what happened and the new grid |
| `get_hint` | The free hint, the next move of a shortest solution |
| `reset_puzzle` | Puts the puzzle back at its start |
| `get_station` | The five station rooms and which robots are in them |

Solving the last puzzle of a robot rescues it in the station, as in the game. Wrong requests, such as a move before a puzzle is started, are answered with text that starts with `Error`. The grid is plain text, the same characters as the puzzle files, with doors, buttons and heavy crates explained under it, because a crate can cover a button.

## AI test run

`tools/RobotRescue.AiRun` lets Claude Haiku 5.5 play every puzzle through the test interface and writes a report of stuck or unfair puzzles. It costs money, needs `ANTHROPIC_API_KEY` and is started by hand; it never runs in CI. See [docs/ai-test-run.md](docs/ai-test-run.md).

To export the game to a phone, see [docs/android-export.md](docs/android-export.md).

## Set up a Windows laptop

One script installs everything needed to build the game and export it to an Android phone: Git, the .NET 10 SDK, OpenJDK 17, Godot 4.8 (.NET) with its export templates, the Android SDK parts Godot 4.8 asks for, and a debug keystore. It is safe to run again.

```powershell
powershell -ExecutionPolicy Bypass -File scripts\bootstrap-windows.ps1
```

Afterwards, open a new terminal. To export to a phone, turn on USB debugging on it, plug it in, and check that `adb devices` lists it.
