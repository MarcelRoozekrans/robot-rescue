# Art for Home Rock

The approved art for chapter 1, made with Nano Banana 3 and checked against `style-pack/STYLE.md`.
These are source files. The game still uses the placeholders in `game/assets/`; wiring the new art
in is part of the code issues (#31, #42, #43, #44, #46).

| Folder | What | Size |
|--------|------|------|
| `tiles/` | The twelve puzzle pieces seen from above, see `tiles/README.md` | 512 by 512 |
| `places/` | The five places with their stuck robot, and the map of Home Rock | 756 by 1344, portrait |
| `story/` | The three opening pictures: the Spark bursts, the robots scatter, Bolt at the station | 756 by 1344, portrait |
| `characters/<robot>/` | Each robot as a part sheet for 2D animation, the parts cut out one per file, and `parts.json` with where each part sat on the sheet | sheet 1024 by 1024 |
| `characters/bolt/faces/` | Bolt's six faces, drawn on top of his empty face screen | 416 by 416 each |
| `rooms/` | The five station rooms, each with a sign of who lives there | 960 wide |
| `effects/` | The Spark shard | 512 by 512 |

## Places and robots

| Place | File | Robot | Room |
|-------|------|-------|------|
| Crash Crater | `places/crash-crater.png` | Blink | `rooms/landing-pad.png` |
| Cargo Field | `places/cargo-field.png` | Stack | `rooms/charging-bay.png` |
| Gate Caves | `places/gate-caves.png` | Pip | `rooms/crew-quarters.png` |
| Boulder Ridge | `places/boulder-ridge.png` | Hook | `rooms/lookout-tower.png` |
| Fog Hollow | `places/fog-hollow.png` | Hum and Glim | `rooms/repair-bay.png` |

Each place keeps the middle of the picture calm, so the puzzle grid can sit on top and the edges
still show the place.

## Robot parts

The parts in `characters/<robot>/` are numbered in reading order of the sheet (top row first, left to
right). They are not named yet; whoever rigs a robot names them. Bolt's head has an empty face screen:
the game puts one of the six faces on it (`happy` is the default).

Known weak spots: most hands have five fingers where the style asks for three-finger mitts, and
Stack, Pip and Hum have light cyan eyes. Both are hard to see at phone size.

All images were reduced to 256 colours, which keeps them under 7 MB in total without a visible
difference. Every image and its prompt is logged in `style-pack/assets.md`.
