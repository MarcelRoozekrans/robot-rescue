# Open a station room for every rescued robot

Status: agreed (2026-12-17)

## Goal

Every robot the player rescues on Home Rock opens the next room of the rescue station, where that robot then lives.

## Context

The second of two small specs for phase 1. It picks up where [rescue the Home Rock robots with grid puzzles](rescue-the-home-rock-robots-with-grid-puzzles.md) ends: that spec hands a rescued robot to the station. The workshop moves to phase 2. Engine: [ADR-275](../adr/0275-build-the-mobile-game-in-godot-47-with-c-confirmed-by-an-android-export-spike.md).

## Scope

In:

- The station is the home screen: the game opens on it, the next rescue starts from it, and the player returns to it after each rescue.
- Five fixed rooms in a fixed order. The player does not choose or place rooms. Working names, in opening order: Landing pad, Charging bay, Crew quarters, Lookout tower, Repair bay.
- A short celebration once all five robots are rescued: the robots cheer, the Spark shard lights up, and the Lookout tower shows Frost Moon, still locked.
- Each rescued robot opens the next closed room; there is no currency or cost.
- The rescued robot moves into its room and plays a small animation when tapped. Rooms have no effect on the puzzles.
- Opened rooms and their robots stay after the app is closed and reopened.
- Station state (which rooms are open, which robot lives where) lives in plain .NET, independent of Godot (ADR-275).
- Little reading and multilingual, as in the rescue spec: any text comes from a translation file.

Out:

- Placing, moving or choosing rooms (no base builder).
- Room upgrades, bonuses or effects on play.
- Currency, parts or costs.
- The workshop and combining parts (phase 2).
- Robot jobs while the player is away.
- Decorating the station.
- Sound and music, and final art: placeholder art in the style of `art/style-pack/` is enough.

## Acceptance criteria

1. Given the app is started, when it finishes loading, then the station is the first screen.
2. Given no robot is rescued yet, when the station shows, then all five rooms are closed and the next rescue can be started from the station.
3. Given a rescue was just completed, when the player returns to the station, then the next closed room opens with a visible opening moment and the rescued robot is in it.
4. Rooms open in the same fixed order in every game.
5. Given all 5 robots are rescued, then all five rooms are open, each with a different robot.
6. Given a room is open, when the player taps its robot, then the robot plays a short animation.
7. Given rooms are open, when the app is closed and reopened, then the same rooms are open with the same robots.
8. The station state and the room order have unit tests that run without Godot.
9. No station screen needs more than one short sentence, and all text comes from a translation file.
10. Given the fifth robot is rescued, when the player returns to the station, then the celebration plays once (robots cheer, the Spark shard lights up, the Lookout tower shows Frost Moon as locked), and afterwards the full station stays on screen.

## Open questions

- *Final room names: the working names stand until they are renamed.*

## Tasks

#6, #7, #8, #10, #11 in the [Phase 1: Home Rock milestone](https://github.com/MarcelRoozekrans/robot-rescue/milestone/1).
