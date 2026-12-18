# Three sounds for push, door and rescue

Status: agreed (2026-12-18)

## Goal

A push, an opening door and a rescue each sound different, so the player hears what happened.

## Context

The [rescue spec](rescue-the-home-rock-robots-with-grid-puzzles.md) left sound out of phase 1; these three sounds were moved into phase 1. They follow a sound guide for the game.

## Scope

In:

- Three short sounds: a crate is pushed, a door opens, a robot is rescued.
- A sound on/off switch on the station, remembered after a restart.

Out:

- Music, voices, other sound effects.
- A volume slider.

## Acceptance criteria

1. Given a crate moves because Bolt pushed it, then the push sound plays once.
2. Given a door opens, then the door sound plays once.
3. Given a robot is rescued, then the rescue sound plays once.
4. A blocked move plays no sound.
5. Given sound is switched off, then no sound plays, and it stays off after a restart.
6. Each sound lasts at most one second and follows the game's sound guide.

## Open questions

None.
