# Home Rock in ten puzzles, one pair per robot

Status: agreed (2026-12-18)

## Goal

Home Rock has ten puzzles in five pairs, and every puzzle needs the element it is meant to teach.

## Context

Builds on [rescue the Home Rock robots with grid puzzles](rescue-the-home-rock-robots-with-grid-puzzles.md) and changes two of its criteria: criterion 1 (now ten puzzles, rescuing five robots) and criterion 6 (now also: each new element is needed). Today puzzle 2 can be solved without a push and the finale without any crate, and robot 1 sits in puzzle 1 but is only rescued after puzzle 2.

## Scope

In:

- The ten grids below replace the eight Home Rock puzzles, in this order.
- A new tile, the gate: reaching it solves the puzzle without a rescue. The first puzzle of each pair ends at a gate, the second at its robot.
- A robot is rescued when Bolt reaches it in the second puzzle of its pair; the station opens a room per rescued robot, as now. The second robot in 5B is a friend of robot 5 and shares its room.
- The hint, reset, solver, saving and the puzzle check work with gates.
- A check that fails when a puzzle can be solved without the element it teaches.

Out:

- New art for the gate or for tiles seen from above.
- Story pictures, the map, room signs and sounds (their own specs).
- Other planets.

## The ten puzzles

| Pair | Puzzle | Teaches | Reaches | Size | Shortest | Cannot be solved without |
|------|--------|---------|---------|------|----------|--------------------------|
| 1 | 1A | walk | gate | 3x3 | 4 | walking only |
| 1 | 1B | walk | robot 1 | 5x4 | 8 | walking only |
| 2 | 2A | push (new) | gate | 5x3 | 6 | push |
| 2 | 2B | push, practise | robot 2 | 7x6 | 10 | push |
| 3 | 3A | door (new) | gate | 5x5 | 10 | push, door |
| 3 | 3B | door, practise | robot 3 | 7x5 | 14 | push, door |
| 4 | 4A | heavy crate (new) | gate | 5x4 | 12 | push, heavy |
| 4 | 4B | heavy crate, practise | robot 4 | 7x5 | 14 | push, heavy |
| 5 | 5A | finale: everything | gate | 6x5 | 13 | push, door, heavy |
| 5 | 5B | finale: two robots (new) | robot 5 | 7x5 | 15 | push, door |

```text
1A:      1B:       2A:       2B:
  @..      .....     ..#..     ..#....
  .#.      #..#.     #....     ..$#.R.
  ..G      @..#R     @$..G     ..#$#..
           ##..#               ...@.#.
                               ..#...$
                               .......
3A:      3B:       4A:       4B:
  1..aG    .R.#...   .A.@#     ..R.#$.
  ..#..    ...#.##   G$.$.     #.##...
  ...#.    .##@#..   #....     ...#..$
  $...#    $..$..#   .#..1     ....A@1
  ..@$.    a....1.             ....#..
5A:        5B:
  ...#G2     ...RaR.
  ....bA     .$##..#
  $@.#$.     #......
  1#....     ..$..1.
  ......     ......@
```

Legend: `@` Bolt, `R` stuck robot, `G` gate (new), `$` crate, `A` heavy crate (moves while button `1` is pressed), `1` and `2` buttons, `a` and `b` doors (open while every button of the same number is pressed), `#` wall, `.` floor. The moves and the last column were measured with a solver that follows the game's rules.

## Acceptance criteria

1. Home Rock contains exactly ten puzzles, in the order and with the grids above.
2. Given Bolt reaches a gate, then the puzzle is solved and no robot is rescued.
3. Given Bolt reaches the robot in the second puzzle of a pair, then that robot is rescued and stays rescued after a restart.
4. Solving all ten puzzles rescues five different robots and opens all five rooms.
5. The puzzle check fails when puzzle 2A, 2B or 5B can be solved without moving a crate, when 3A, 3B or 5A can be solved with every door closed, or when 4A, 4B or 5A can be solved without moving a heavy crate.
6. Every puzzle passes the existing checks: solvable, at most 7 by 7, shortest solution at most 15 moves, at most one new element compared with the puzzle before.
7. Given a puzzle with a gate in progress, when the player asks for a hint, then the hint shows a move towards the gate.
8. A save made with the old eight puzzles still loads: rescued robots and open rooms stay, and the player continues with the next unsolved pair.

## Open questions

None.
