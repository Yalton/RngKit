// No `using Godot;` — this file is pure C#, engine-free.
// Counter-based RNG interface; must persist a single ulong state for save/load resume.
// Unit-testable without Godot or any other host dependency.

namespace RngKit;

/// <summary>
/// Counter-based serializable random number generator interface.
///
/// <para>
/// Implementations carry a single serializable <see cref="State"/> (a ulong counter).
/// Saving <c>State</c> and assigning it to a fresh instance resumes the exact sequence from
/// that point — the deterministic-continuation mechanism a save/load system depends on.
/// </para>
///
/// <para>
/// <b>Why NOT System.Random?</b> <c>System.Random</c> cannot persist its internal state.
/// Re-seeding from a tick counter loses position within the sequence; the reloaded game
/// would produce different draws than a run that never saved. Counter-based IRng with
/// persisted state is the only approach that replays exactly.
/// </para>
///
/// <para>No <c>using Godot;</c> — engine-free; works in a plain .NET assembly too.</para>
/// </summary>
public interface IRng
{
    /// <summary>
    /// Single serializable counter. Snapshot this value, assign it to a new instance,
    /// and the next <see cref="NextUlong"/> call continues the exact sequence from that point.
    /// </summary>
    ulong State { get; set; }

    /// <summary>Returns a pseudo-random ulong over the full [0, 2^64) range.</summary>
    ulong NextUlong();

    /// <summary>
    /// Returns an unbiased pseudo-random int in [0, max). Uses rejection sampling
    /// (reject draws in the modulo-bias region, then take the rest mod max) to
    /// eliminate modulo bias. <paramref name="max"/> &lt;= 1 always returns 0.
    /// </summary>
    int NextInt(int max);

    /// <summary>Returns a pseudo-random double in [0, 1) with 53-bit precision (IEEE 754 mantissa).</summary>
    double NextDouble();
}
