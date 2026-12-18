# Android export

How to export the Godot project in `game/` to an APK and run it on an Android phone. This is the result of the export spike in [ADR-275](adr/0275-build-the-mobile-game-in-godot-47-with-c-confirmed-by-an-android-export-spike.md).

## Versions used

| Part | Version |
| --- | --- |
| Godot | 4.7 stable, .NET (mono) edition (`4.7.stable.mono.official.5b4e0cb0f`) |
| Godot.NET.Sdk | 4.7.0 |
| Target framework | `net9.0` (SDK pinned to 9.x in `global.json`) |
| Export templates | 4.7.stable.mono |
| JDK | Temurin 17 |
| Android SDK | platform-tools, build-tools 35.0.1, platform android-35, cmdline-tools latest, CMake 3.10.2.4988404, NDK 28.1.13356709 |
| Renderer | Mobile (Vulkan) |
| ABI | arm64-v8a only |
| Package name | `nl.robotrescue.game` |

## Steps

1. Run `scripts\bootstrap-windows.ps1` once. It installs the tools above and sets the environment variables. Open a new terminal afterwards.
2. Make Godot know the SDK paths: in the editor, Editor Settings > Export > Android, set the Java SDK path (the JDK 17 folder) and the Android SDK path (`%LOCALAPPDATA%\RobotRescue\tools\android-sdk`). Headless exports read the same two settings from `%APPDATA%\Godot\editor_settings-4.7.tres`.
3. Build the C# project and import the resources:

   ```powershell
   cd game
   dotnet build RobotRescue.csproj
   godot --headless --path . --import
   ```

4. Export a debug APK with the `Android` preset from `export_presets.cfg`:

   ```powershell
   mkdir export
   godot --headless --path . --export-debug Android export/robot-rescue.apk
   ```

5. Plug in the phone with USB debugging on, and install and start it:

   ```powershell
   adb install -r export\robot-rescue.apk
   adb shell monkey -p nl.robotrescue.game -c android.intent.category.LAUNCHER 1
   ```

The spike scene was a counter that went up on every tap. It has been replaced by the puzzle screen; the export steps did not change.

## Things that were needed

- **A solution file in `game/`** (`RobotRescue.sln`, containing `RobotRescue.csproj`). Without it the export prints "no solution file was found", still produces an APK, but leaves the C# assembly out. That APK installs and then crashes on the first frame (null function pointer in `libgodot_android.so`), which looks like a renderer problem but is not. Always read the export output for `ERROR` lines.
- **A project icon** (`config/icon`), or the export reports an error.
- **ETC2/ASTC texture import** must be on (`rendering/textures/vram_compression/import_etc2_astc`, set in `project.godot`), or the export is refused.
- The debug keystore comes from the environment variables set by the bootstrap script (`GODOT_ANDROID_KEYSTORE_DEBUG_*`).
- Godot prints "Exporting to Android when using C#/.NET is experimental". The export still completes.
- Some phones refuse `adb install` until the install is allowed on the phone itself (`INSTALL_FAILED_USER_RESTRICTED`). On many phones this is the developer option "Install via USB" (sometimes called "USB debugging (Security settings)"), or a prompt on the screen that must be accepted.
- Without `global.json`, a machine with a newer .NET SDK builds the project with that SDK. The project still targets `net9.0`, but the pin keeps builds the same everywhere.

## Result

- Export: works, headless, from a clean checkout.
- Run on a phone: tested on a Qualcomm Adreno 735 phone with Android 16 using the Mobile (Vulkan) renderer. The app starts and the .NET runtime loads. Tap behaviour: confirmed by hand, see the pull request.

## Blockers

None so far.
