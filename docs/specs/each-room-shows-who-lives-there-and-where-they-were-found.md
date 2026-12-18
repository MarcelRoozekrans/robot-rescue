# Each room shows who lives there and where they were found

Status: agreed (2026-12-18)

## Goal

Each open room in the station tells which robot lives there and where it was rescued, so the station tells the story of the rescues.

## Context

Builds on [open a station room for every rescued robot](open-a-station-room-for-every-rescued-robot.md), which keeps rooms without effect on play.

## Scope

In:

- An open room shows a small sign with its robot's name and a small picture of the place where the robot was stuck (the same place as in the story picture before its pair and on the map, see [the map spec](a-map-of-home-rock-with-five-places.md)).
- Tapping the sign shows the place picture large; one tap closes it.
- Names come from the translation files, so they can be renamed.

Out:

- Bonuses, upgrades or any effect on play.
- Decorating rooms.

## Acceptance criteria

1. Given a room is open, then it shows a sign with the name of the robot that lives there and a small picture of where it was found.
2. Given a room is closed, then it shows no sign.
3. Given an open room, when the player taps its sign, then the place picture shows large, and one tap closes it.
4. The robot names on the signs come from the translation files and change with the language.
5. Signs and pictures survive a restart, as the open rooms do.

## Open questions

None. The robot names are working names and may be renamed.
