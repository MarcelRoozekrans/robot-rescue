# ADR-278: Move Robot Rescue to Godot 4.8 and .NET 10

Changes the engine version of [ADR-275](0275-build-the-mobile-game-in-godot-47-with-c-confirmed-by-an-android-export-spike.md); the rest of ADR-275 stands.

## Status

accepted (2026-12-18)

## Context

- ADR-275 chose Godot 4.7 with C#, which targets .NET 9.
- Godot 4.8 became stable on 2026-12-10. Its .NET build needs .NET 10 or newer; the minimum was raised from .NET 8. Its editor can download and set up the Android and Java SDKs itself, and C# 14 is supported.
- Renovate opened pull request #51 to update Godot.NET.Sdk to 4.8.0. Its build fails: GodotSharp 4.8.0 supports only net10.0, and the project targets net9.0.
- .NET 10 is the current long-term support release; .NET 9 is a standard-term release.
- CI takes its SDK from `global.json`, so the workflow itself does not change.

Options considered: stay on Godot 4.7 and .NET 9 until phase 1 is done, or move now.

## Decision

- Robot Rescue moves to **Godot 4.8 with C# on .NET 10**: every project targets net10.0, `global.json` pins the 10.0 SDK, and the game uses Godot.NET.Sdk 4.8.
- The Windows bootstrap script installs Godot 4.8 (.NET) with its export templates and the .NET 10 SDK.
- The move is one issue in milestone 2, done before the game issues that follow it, and closes pull request #51.
- Game logic stays in plain .NET, as ADR-275 says.

## Consequences

- The project is on a long-term support .NET.
- A development machine needs Godot 4.8 and the .NET 10 SDK; the Android SDK setup may get simpler.
- The Android export is checked again on a phone after the move, because the export path changed.
