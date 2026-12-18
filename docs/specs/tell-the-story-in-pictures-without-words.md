# Tell the story in pictures, without words

Status: agreed (2026-12-18)

## Goal

The player understands why robots need rescuing, from a short opening and one picture before each rescue, without reading.

## Context

Today the game shows no story at all. The story: the Spark, the energy core of a small galaxy, has burst and scattered little robots over tiny planets; Bolt and a small rescue station bring them home. No enemies: the world itself is the obstacle.

## Scope

In:

- An opening of three pictures on the first start: the Spark bursts, the robots scatter over the planets, Bolt and the small rescue station. The player taps to go to the next picture.
- Before each pair of puzzles, one picture of where its robot is stuck: its place from the five places in [the map spec](a-map-of-home-rock-with-five-places.md).
- The opening can be skipped with one tap, and seen again from the station.
- The pictures follow `art/style-pack/STYLE.md`; they carry no text.

Out:

- Spoken or written story, voice-over, music.
- Animated cut scenes.
- Story for other planets.

## Acceptance criteria

1. Given the game starts for the first time, then the three opening pictures show in order before the station, one per tap.
2. Given the opening is showing, when the player taps skip, then the station shows.
3. Given the opening was seen, when the game starts again, then it goes straight to the station.
4. Given the station, when the player chooses to see the opening again, then the three pictures show.
5. Given the player starts a pair, then the picture of where that pair's robot is stuck shows first, and one tap starts the puzzle.
6. No picture contains text, and any text on these screens comes from the translation files, at most one short sentence.

## Open questions

None.
