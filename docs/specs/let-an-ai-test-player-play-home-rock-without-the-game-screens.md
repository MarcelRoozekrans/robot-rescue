# Let an AI test-player play Home Rock without the game screens

Status: agreed (2026-12-17)

## Goal

An AI agent can play every Home Rock puzzle and the station progress through the game logic alone, so stuck, unfair or broken levels are found before a person plays them.

## Context

Builds on the two phase 1 specs: [rescue the Home Rock robots with grid puzzles](rescue-the-home-rock-robots-with-grid-puzzles.md) and [open a station room for every rescued robot](open-a-station-room-for-every-rescued-robot.md). Both keep their rules in plain .NET, independent of Godot ([ADR-275](../adr/0275-build-the-mobile-game-in-godot-47-with-c-confirmed-by-an-android-export-spike.md)), which is what makes this possible.

The AI test-player is for testing only. This spec plays the game logic without Godot; playing through the real game screens comes later, as its own spec.

## Scope

In:

- A small test interface on the .NET game logic, exposed as an MCP server, with tools to: list puzzles, start a puzzle, see the current grid, make a move, ask for a hint, reset, and read the station state.
- The interface uses the same rules code as the game; it has no rules of its own.
- The grid is returned in a form an agent can read without images (for example a text grid with a legend).
- A test run in which an AI agent plays all Home Rock puzzles in order and writes a report per puzzle: solved or not, moves used, hints used, and where it got stuck.
- A deterministic test-player (no AI) that plays the same interface with the solver, so the interface itself is tested in CI.
- The AI test run is started by hand, for now.
- Claude Haiku 5.5 plays the run; a puzzle Haiku does not solve is replayed once with Claude Sonnet 5.5, so a hard puzzle can be told apart from a weak model.
- The report flags a puzzle as a problem when it stays unsolved, or when it needed three or more hints.

Out:

- Driving the real Godot screens: taps, screenshots, checking what a player sees (later spec).
- The AI as part of the game for players (watch mode, opponent).
- Changing puzzles automatically based on the report.
- Other planets.

## Acceptance criteria

1. The MCP server offers the tools listed under Scope, and each tool works on the same .NET rules code the game uses.
2. Given a puzzle in progress, when the same moves are made through the test interface and through the rules code directly, then both end in the same grid.
3. The grid that the interface returns can be read as text; a test checks that it matches the puzzle state.
4. The deterministic test-player solves every Home Rock puzzle through the interface, and this runs in CI.
5. Given a full AI test run, then a report exists with, per puzzle: solved yes or no, moves used, hints used, and the last grid when not solved.
6. After a test run in which every puzzle was solved, the station state shows all five rooms open, as the station spec requires.
7. The MCP server is not part of the app that ships to the phone.
8. Given a puzzle Haiku does not solve, when the run continues, then that puzzle is replayed once with Sonnet, and the report shows both results.
9. Given a finished run, then the report lists as problems exactly the puzzles that stayed unsolved or needed three or more hints.
10. The AI test run starts with one command by hand and does not run in CI.

## Open questions

None.

## Tasks

#12, #13, #14 in the [Phase 1: Home Rock milestone](https://github.com/MarcelRoozekrans/robot-rescue/milestone/1).
