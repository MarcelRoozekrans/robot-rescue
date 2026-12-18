# ADR-275: Build the mobile game in Godot 4.7 with C#, confirmed by an Android export spike

## Status

accepted (2026-12-17); engine version changed to Godot 4.8 with .NET 10 by [ADR-278](0278-move-robot-rescue-to-godot-48-and-net-10.md) (2026-12-18)

## Context

The game is a mobile game, built first as a fun project and a showcase of .NET work, and only later possibly as a commercial product. Android comes first. Both candidate engines use C#.

- **Unity** has the most mature mobile tooling and asset store. Unity Personal is free only while the total revenue and funding of the licensee stay under $200,000 for the most recent twelve months; above that, Unity Pro costs about $2,310 per seat per year. When built through a company, Personal may not be allowed. Unity's IL2CPP backend uses the Boehm garbage collector rather than the .NET runtime.
- **Godot** is MIT-licensed and free regardless of company size. C# runs on the standard .NET runtime, so zero-allocation .NET libraries and an engine-independent simulation run unchanged. Build and iteration times are much shorter, and 2D skeletal animation is built in. C# export to Android has existed since Godot 4.2 and is still marked experimental in the Godot documentation.
- The game logic is planned as an engine-independent .NET simulation, which keeps the cost of switching engines low.

Options considered: Unity, Godot. Sources: [Godot: exporting for Android](https://docs.godotengine.org/en/latest/getting_started/workflow/export/exporting_for_android.html), [Unity licence compliance](https://unity.com/en/pages/license-compliance).

## Decision

- The game is built in **Godot 4.7 with C#**.
- The first task of phase 1 is an **Android export spike**: a minimal C# scene exported and run on a real Android phone.
- If the spike fails and cannot be fixed within reasonable effort, the decision is revisited with Unity as the fallback.
- Game logic that is not presentation stays in plain .NET, independent of the engine.

## Consequences

- No licence cost, whatever the company's revenue.
- .NET libraries and the simulation can be shared between the client and a possible server.
- Fast iteration suits play-testing with young players.
- C# on Android carries the risk of an experimental export path; the spike surfaces it on day one.
- Fewer ready-made assets than the Unity Asset Store; art comes from AI image models in the style of `art/style-pack/`.
- If a commercial release becomes the main goal, this decision should be reviewed.
