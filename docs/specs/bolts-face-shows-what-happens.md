# Robot Rescue: Bolt's face shows what happens

Status: agreed (2026-12-18)

## Goal

Bolt's face screen shows how he feels about what happens in play, without words.

## Context

Bolt's six faces are in `art/characters/bolt/faces/`: happy, focused, surprised, thinking, proud and sleepy. Builds on the robot parts issue, which puts Bolt together with an empty face screen and the happy face.

## Scope

In:

- Bolt's face screen shows one of six faces:
  - **happy**: by default, at the station, and for two seconds after a rescue;
  - **focused**: while a puzzle is being played;
  - **surprised**: for one second when a door opens or a gate or robot comes into reach;
  - **thinking**: while the hint is shown, and when the game says the player is stuck;
  - **proud**: at the station when all five rooms are open;
  - **sleepy**: while Bolt stands next to a fog square.
- Faces change at once, no animation between them.

Out:

- Faces for the other robots.
- Sound, words or animation of the face.

## Acceptance criteria

1. Given the station, then Bolt shows the happy face; given all five rooms are open, then he shows the proud face.
2. Given a puzzle is being played and nothing else applies, then Bolt shows the focused face.
3. Given the player asks for a hint or the game says the player is stuck, then Bolt shows the thinking face while that lasts.
4. Given a door opens, then Bolt shows the surprised face for one second.
5. Given Bolt stands on a square next to fog, then he shows the sleepy face until he moves away.
6. Given a rescue, then Bolt shows the happy face for two seconds.
7. The rule that picks the face lives in plain .NET and is covered by tests; the game only shows the chosen face.

## Open questions

- None.
