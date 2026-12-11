// No `using Godot;` — this file is pure C#, engine-free.
// SplitMix64 counter-based RNG with single serializable ulong state.
// Restored via the State property assignment.
// Algorithm: Steele & Vigna 2014 "Fast splittable pseudorandom number generators" (BigCrush-pass).

namespace RngKit;

/// <summary>
/// SplitMix64 counter-based serializable RNG.
///
/// <para>
/// State is a single <c>ulong</c> counter advanced by the Weyl increment
/// <c>0x9e3779b97f4a7c15UL</c> (golden-ratio-derived) each call. The output mixes the
/// incremented counter with two MUL+XOR steps and a final XOR-shift to produce a
/// well-distributed 64-bit value. Passes BigCrush (Steele &amp; Vigna 2014).
/// </para>
///
/// <para>
/// Save/load: <see cref="State"/> is a public get/set property. The caller snapshots it
/// before save, then assigns it back after load. The very next <see cref="NextUlong"/> call
/// continues the exact sequence from that point (deterministic-continuation invariant).
/// </para>
///
/// <para>No <c>using Godot;</c> — engine-free; no heap allocation in steady state.</para>
/// </summary>
public sealed class SplitMix64Rng : IRng
{
    // -----------------------------------------------------------------------
    // Serializable state — single ulong counter.
    // -----------------------------------------------------------------------

    /// <inheritdoc/>
    public ulong State { get; set; }

    // -----------------------------------------------------------------------
    // Construction
    // -----------------------------------------------------------------------

    /// <summary>Creates an instance seeded with <paramref name="seed"/>.</summary>
    public SplitMix64Rng(ulong seed)
    {
        KitLive.Announce();
        State = seed;
    }

    // -----------------------------------------------------------------------
    // Core RNG — Weyl sequence + two MUL/XOR mixing steps (SplitMix64 canonical form).
    // -----------------------------------------------------------------------

    /// <inheritdoc/>
    public ulong NextUlong()
    {
        // Advance counter by the golden-ratio-derived Weyl increment.
        State += 0x9e3779b97f4a7c15UL;
        ulong z = State;

        // Two mixing rounds — bijective, high avalanche.
        z = (z ^ (z >> 30)) * 0xbf58476d1ce4e5b9UL;
        z = (z ^ (z >> 27)) * 0x94d049bb133111ebUL;
        return z ^ (z >> 31);
    }

    // -----------------------------------------------------------------------
    // Unbiased integer in [0, max) — rejection sampling plus modulo.
    // -----------------------------------------------------------------------

    /// <inheritdoc/>
    public int NextInt(int max)
    {
        // Edge case: max <= 1 always returns 0 (prevents division by zero, max=1 is trivial).
        if (max <= 1) return 0;

        // Rejection sampling: ulong.MaxValue is not necessarily divisible by max,
        // so we reject values in the overflow region to avoid modulo bias, then
        // take the draw mod max. Simple, not Lemire's divisionless variant (which
        // avoids the per-call modulo via a 128-bit multiply and only computes it
        // in the rare rejection branch) — this computes x % max on every call.
        // Expected iterations: < 2 on average (rejection probability < 1/max).
        ulong limit = ulong.MaxValue - (ulong.MaxValue % (ulong)max);
        ulong x;
        do { x = NextUlong(); } while (x >= limit);
        return (int)(x % (ulong)max);
    }

    // -----------------------------------------------------------------------
    // Unit-interval double — 53-bit precision (IEEE 754 double mantissa).
    // -----------------------------------------------------------------------

    /// <inheritdoc/>
    public double NextDouble()
    {
        // Right-shift 11 bits to get 53 bits of randomness, then scale to [0, 1).
        return (NextUlong() >> 11) * (1.0 / (1UL << 53));
    }
}
