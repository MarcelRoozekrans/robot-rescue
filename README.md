# Robot Rescue

A small mobile puzzle game (working name) built with Godot 4.7 and C#. You captain a little rescue station, and with your robot Bolt you rescue lost robots on tiny planets by solving short grid puzzles. No weapons, no fighting.

Phase 1 is Home Rock: the first planet, playable from the first to the last robot on an Android phone.

## Where things are

- `docs/specs/`: what we build and how we know it is done.
- `docs/adr/`: decisions and why we made them.
- `art/style-pack/`: the art style, its reference image and the asset log.
- Work is tracked in the [Phase 1: Home Rock milestone](https://github.com/MarcelRoozekrans/robot-rescue/milestone/1). Issues run lowest number first.

The code layout (`src/`, `tests/`, `game/`) is set up in issue #2.

## Set up a Windows laptop

One script installs everything needed to build the game and export it to an Android phone: Git, the .NET 9 SDK, OpenJDK 17, Godot 4.7 (.NET) with its export templates, the Android SDK parts Godot 4.7 asks for, and a debug keystore. It is safe to run again.

```powershell
powershell -ExecutionPolicy Bypass -File scripts\bootstrap-windows.ps1
```

Afterwards, open a new terminal. To export to a phone, turn on USB debugging on it, plug it in, and check that `adb devices` lists it.
