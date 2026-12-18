# AI test run

One command lets an AI model play every Home Rock puzzle through the test interface and writes a report. It is for finding puzzles that are stuck, unfair or unclear, before a person plays them. It costs money, runs by hand and never runs in CI.

## Run it

Set an Anthropic API key in your shell for this run. The tool reads `ANTHROPIC_API_KEY` and never stores it or writes it to the report.

```powershell
$env:ANTHROPIC_API_KEY = "<your key>"
dotnet run --project tools/RobotRescue.AiRun
```

The command prints what it is going to do and what it costs, and waits for you to type `yes`. Nothing is sent before that.

| Option | Meaning | Default |
|--------|---------|---------|
| `--yes` | Skip the question and start | ask first |
| `--max-cost <usd>` | Stop the run when its own count reaches this many US dollars | 5 |
| `--max-tool-calls <n>` | Most tool calls for one model on one puzzle | 80 |
| `--report <path>` | Where to write the report | `ai-run-reports/home-rock-<date>-<time>.md` |

The exit code is 0 when the run finished, 1 when you did not type yes, 2 for a wrong option or a missing key, and 3 when the run stopped early. A stopped run still writes its report.

## What it does

- Claude Haiku 5.5 plays all puzzles in order. The run starts each puzzle itself, so the order holds whatever the model does.
- A puzzle Haiku does not solve is started again and replayed once by Claude Sonnet 5.5, so a hard puzzle can be told apart from a weak model. The report shows both results.
- The models play through the same MCP server as `tools/RobotRescue.TestMcp`, started inside the run and used over the MCP protocol, so it is the same rules code as the game. The models get four tools: `move`, `get_grid`, `get_hint` and `reset_puzzle`.
- The models are told the rules of the game, like a player who has seen the tutorial. They are not told the solution.
- A puzzle counts as solved when the interface says so.

## The report

A markdown file with:

- the problems, then a row per puzzle and model with solved, moves used, hints used and how the attempt ended, then the last grid of every attempt that did not solve its puzzle, then the station at the end.
- **Problems** are exactly the puzzles that stayed unsolved by every model that tried, and the puzzles that needed three or more hints. Hints are added over all attempts on a puzzle. A puzzle that Haiku failed and Sonnet solved without hints is not a problem by that rule; both results are in the table so you can judge it.
- Moves counts every move the interface accepted, including a move into a wall.
- The cost is the tool's own count from the token numbers the API returns. It is not a bill; check your account for that.

Reports go to `ai-run-reports/`, which git ignores. They hold puzzle names, grids and counts only.

## Limits

- The run stops at the cost cap and the report says which puzzles were not played. Puzzles that were not played are never listed as problems.
- An error from the API or the test interface stops the run. The report keeps everything finished before it.
- It does not drive the Godot screens and it does not change puzzles.

## How it is tested

`tests/RobotRescue.AiRun.Tests` runs on every `dotnet test RobotRescue.sln` and never calls the real API. Scripted players stand in for the models and play through the real test interface; the Anthropic adapter is tested with the real SDK against a small HTTP server inside the test; the command line tool is started as a process and stopped before its first request. The first real run is the first time the adapter talks to the real API.
