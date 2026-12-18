using System.Collections.Immutable;
using System.Numerics;

namespace RobotRescue.Core.Puzzles;

/// <summary>
/// Everything that changes while a puzzle is played: where Bolt is, where the crates
/// are, which robots are rescued and which fog is cleared. Immutable, with value equality, so a solver can
/// keep states in a set.
/// </summary>
public sealed class PuzzleState : IEquatable<PuzzleState>
{
    /// <param name="bolt">Bolt's square.</param>
    /// <param name="crates">The crates, in any order.</param>
    /// <param name="rescuedMask">Bit i is set when robot i of the definition is rescued.</param>
    /// <param name="clearedFogMask">Bit i is set when fog i of the definition is cleared.</param>
    public PuzzleState(Position bolt, IEnumerable<Crate> crates, int rescuedMask, long clearedFogMask = 0)
    {
        Bolt = bolt;
        Crates = crates
            .OrderBy(c => c.Position.Y).ThenBy(c => c.Position.X).ThenBy(c => c.HeavyChannel)
            .ToImmutableArray();
        RescuedMask = rescuedMask;
        ClearedFogMask = clearedFogMask;
    }

    public Position Bolt { get; }

    /// <summary>The crates, ordered by row and then column.</summary>
    public ImmutableArray<Crate> Crates { get; }

    public int RescuedMask { get; }

    public long ClearedFogMask { get; }

    public bool IsFogCleared(int fogIndex) => (ClearedFogMask & (1L << fogIndex)) != 0;

    public int RescuedCount => BitOperations.PopCount((uint)RescuedMask);

    public bool IsRobotRescued(int robotIndex) => (RescuedMask & (1 << robotIndex)) != 0;

    public Crate? CrateAt(Position position)
    {
        foreach (var crate in Crates)
        {
            if (crate.Position == position)
            {
                return crate;
            }
        }
        return null;
    }

    public bool Equals(PuzzleState? other) =>
        other is not null
        && Bolt == other.Bolt
        && RescuedMask == other.RescuedMask
        && ClearedFogMask == other.ClearedFogMask
        && Crates.AsSpan().SequenceEqual(other.Crates.AsSpan());

    public override bool Equals(object? obj) => Equals(obj as PuzzleState);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Bolt);
        hash.Add(RescuedMask);
        hash.Add(ClearedFogMask);
        foreach (var crate in Crates)
        {
            hash.Add(crate);
        }
        return hash.ToHashCode();
    }
}
