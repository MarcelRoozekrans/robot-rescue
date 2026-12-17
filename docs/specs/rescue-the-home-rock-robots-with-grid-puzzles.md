# Rescue the Home Rock robots with grid puzzles

Status: agreed (2026-12-17)

## Goal

The player rescues the 5 robots of Home Rock by solving short grid puzzles, and never stays stuck thanks to a free hint.

## Context

Home Rock is chapter 1 of the story. Engine: [ADR-275](../adr/0275-build-the-mobile-game-in-godot-47-with-c-confirmed-by-an-android-export-spike.md), Godot 4.7 with C#. Theme: robot rescue with base building.

This is one of two small specs that together make phase 1: Home Rock playable from the first to the last robot by a young player on an Android phone. The other covers the station ([open a station room for every rescued robot](open-a-station-room-for-every-rescued-robot.md), rooms only, no upgrades). The workshop moves to phase 2. The Android export spike from ADR-275 comes before both.

## Scope

In:

- About 8 grid puzzles of one to two minutes each, together rescuing the 5 robots of Home Rock.
- One core mechanic: Bolt moves on a grid and pushes crates to clear a path to a stuck robot. Each puzzle adds one small twist (for example a heavier crate, a button that opens a door, a second robot to reach).
- A free hint, always available, that shows the next useful move.
- A reset button that puts the puzzle back to its start.
- A rescued robot is marked as rescued and handed to the station.
- Puzzle rules and puzzle state live in plain .NET, independent of Godot (ADR-275).
- Little reading: instructions and hints are shown with arrows, icons or a short demo.
- Multilingual from the start: every text comes from a translation file, none is hard-coded. Dutch and English ship first.

Out:

- Paid skips, timers, scores or stars.
- Other planets and their mechanics.
- Generated puzzles (phase 2 at the earliest).
- What the station does with a rescued robot (station spec).
- Sound and music.
- Final art: placeholder art in the style of `art/style-pack/` is enough.

## Acceptance criteria

1. Home Rock contains at least 8 puzzles, and solving them all rescues 5 different robots.
2. Each puzzle can be solved; an automated check in the .NET puzzle code finds a solution for every puzzle.
3. Given a puzzle in progress, when the player asks for a hint, then the game shows a move that brings the puzzle closer to a solution, at no cost.
4. Given a puzzle in progress, when the player taps reset, then the puzzle returns to its starting position.
5. Given the last crate is cleared, when Bolt reaches the stuck robot, then the robot is marked as rescued and stays rescued after the app is closed and reopened.
6. Each puzzle introduces at most one new element compared with the puzzle before it.
7. No screen needs more than one short sentence, and every instruction also has an arrow, icon or short demo.
8. All text shown to the player comes from a translation file; switching the language changes every text on screen.
9. The puzzle rules and solver have unit tests that run without Godot.
10. A young first-time player solves the first puzzle on an Android phone without help.
11. Every Home Rock puzzle fits in a grid of at most 7 by 7 squares, and its shortest solution, as reported by the solver, takes at most 15 moves.

## Open questions

None.

## Tasks

#1, #2, #3, #4, #5, #7, #8, #9, #11 in the [Phase 1: Home Rock milestone](https://github.com/MarcelRoozekrans/robot-rescue/milestone/1).
