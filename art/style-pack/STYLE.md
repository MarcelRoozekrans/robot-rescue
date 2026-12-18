# Style

- **Look**: bold 2D cartoon game art. Thick, even dark outlines (#1E2630). Flat colour fills with exactly one cel-shade tone per colour, no gradients, no texture noise. Friendly, sturdy robots with chunky rounded shapes and big readable silhouettes; cool and capable, not babyish. Matte painted metal, light from the top left with one small rim highlight. Readable at small phone size.
- **Palette**:
  - `bg-base` #DCE6EE: calm light blue-grey background, floors
  - `bg-deep` #3A4A5C: walls, closed rooms, shadows on the ground
  - `outline` #1E2630: all outlines
  - `robot-red` #E63946, `robot-yellow` #FFC93C, `robot-blue` #2D7FF9: robot bodies (Bolt is blue with yellow)
  - `rescue-green` #2EC27E: goal tile, rescued state, open room light
  - `crate` #B5835A: crates you push
  - `spark` #FFE066: the Spark shard and its glow only
- **Always**:
  - Robots and Bolt: slight three-quarter front view, turned about 20 degrees to the right, drawn as separate parts (head, body, arms, legs or treads) laid out side by side for 2D skeletal animation, transparent background.
  - Puzzle pieces (tiles, crates, walls, doors, buttons, gate, fog, lamp plates): straight from above, so they match the square grid.
  - Rooms, places, the map and story pictures: three-quarter top-down view at about 30 degrees.
  - Single objects: one subject, centred, transparent background, no ground shadow.
  - Saturated colours on what you play with, calm colours behind it. A state is never shown in colour alone.
- **Never**: text, letters, numbers, logos or brand marks; weapons, fighting, damage or anything scary; real people or faces of people; characters or designs from existing games or films; photorealism, 3D render look, gradients, painterly texture; colours outside the palette.
- **Sizes**: *not decided yet.*
- **Model**: Nano Banana 3 (`google/gemini-nano-banana-3`) through OpenRouter. It takes reference images and returns transparent backgrounds, which suits correcting a chosen image by editing it.

References in `references/` count only for what `assets.md` says they count for. Correct an image by editing it ("change only X, keep the rest the same"), not by generating a new one.
