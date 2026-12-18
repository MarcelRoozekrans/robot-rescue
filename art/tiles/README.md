# Puzzle tiles, seen from above

Twelve pieces for the puzzle grid, 512 by 512 px PNG, made for issue #46.
Every piece is seen straight from above. `floor.png` and `wall.png` fill the whole square;
all other pieces have a transparent background and are drawn on top of `floor.png`.

| File | Level character | What it shows |
|------|-----------------|---------------|
| `floor.png` | `.` | Light stone floor, joins seamlessly with copies of itself |
| `wall.png` | `#` | Dark stone block |
| `crate.png` | `$` | Wooden crate you push |
| `heavy-crate.png` | `A` to `I` | Crate with metal bands, moves only while its button is pressed |
| `door-closed.png` | `a` to `i` | Stone slab across the square, blocks the way |
| `door-open.png` | `a` to `i` | Slab slid into the left edge, the square is free |
| `button-up.png` | `1` to `9` | Raised floor button |
| `button-pressed.png` | `1` to `9` | Button pushed in, ring glowing |
| `gate.png` | `G` (planned, #40) | Green ring with an arrow, the goal of the first puzzle of a pair |
| `fog.png` | `f` (planned, #40) | Fog that blocks Bolt and crates |
| `lamp-unlit.png` | `L` (planned, #40) | Lamp plate before Bolt or a crate stands on it |
| `lamp-lit.png` | `L` (planned, #40) | Lamp plate glowing, clears the fog around it |

Gate, fog and lamp plates are not in the level format yet; #40 adds them. Today the parser reads
`a` to `i` as doors and `A` to `I` as heavy crates, so the planned `f` and `G` clash with door `f`
and heavy crate `G`; #40 has to settle the symbols before these tiles can be used.

The colour of a door, button or heavy crate per channel is not in these images; the game tints
or marks them. Known weak spot: the floor's cracks form a faint ring pattern when many floor
tiles sit side by side. The style and the colours come from `art/style-pack/STYLE.md`.
