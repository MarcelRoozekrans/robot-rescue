# A map of Home Rock with five places

Status: agreed (2026-12-18)

## Goal

The player sees Home Rock as one planet with five places, and chooses the next rescue on a map where progress lights up the path.

## Context

Builds on [open a station room for every rescued robot](open-a-station-room-for-every-rescued-robot.md) (the station stays the home screen) and [Home Rock in ten puzzles](home-rock-in-ten-puzzles-one-pair-per-robot.md) (one pair per place). The five places, with working names, are:

| Pair | Place | What it looks like |
|------|-------|--------------------|
| 1 | Crash Crater | the shallow crater where the robots landed when the Spark burst, near the station |
| 2 | Cargo Field | scattered cargo crates from the burst, half buried in dust |
| 3 | Gate Caves | old caves with sliding stone doors and floor buttons |
| 4 | Boulder Ridge | a steep ridge with heavy rocks and boulder crates |
| 5 | Fog Hollow | a low valley where the Fog lies, lit by a glow |

The map, the puzzle backgrounds, the picture before each rescue and the room signs all show these same five places.

## Scope

In:

- A map screen of Home Rock, opened from the station, showing the station, the five places and a path between them.
- At each place not yet rescued, its stuck robot is shown; at a rescued place, a rescued sign.
- Only the next place can be started; places further on are dim. Tapping it starts its pair, with the story picture first.
- After a rescue, the path lights up to that place when the player returns to the map or station.
- Fog on the map: at the start Home Rock lies under fog. Each rescue blows the fog away from its place; after the fifth rescue the whole planet is clear.
- Behind each puzzle grid, the edge of the screen shows the place of its pair.
- Place names come from the translation files.

Out:

- Free choice of the order of places.
- Other planets on the map.
- Map animation beyond the path lighting up.

## Acceptance criteria

1. Given the station, when the player opens the map, then the station, five places and the path between them show.
2. Given no robot is rescued, then only the first place can be started and the other four are dim.
3. Given a place is tapped that is not next, then nothing starts.
4. Given the next place is tapped, then the story picture of its pair shows, then its first puzzle.
5. Given the robot of a place is rescued, when the map shows again, then that place shows a rescued sign and the path is lit up to it.
6. Given a puzzle, then the screen around the grid shows the place of its pair, and the grid itself is unchanged.
7. The map state follows the saved progress and survives a restart.
8. Place names come from the translation files and change with the language.
9. Given no robot is rescued, then fog covers all five places; given a place's robot is rescued, then the fog over that place is gone; given all five are rescued, then no fog is left on the map.

## Open questions

None. The place names are working names and may be renamed.
