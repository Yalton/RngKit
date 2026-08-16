# RngKit (Godot C# addon)

A deterministic, save/load-friendly random number generator for Godot 4 /
C#: a single `IRng` interface plus a `SplitMix64Rng` implementation whose
entire state is one serializable `ulong`. Dependency-free — no Godot API,
no singletons, no `res://` paths.

## Files

| File | Role |
|------|------|
| `IRng.cs` | Interface — `State` (get/set `ulong`), `NextUlong()`, `NextInt(int max)`, `NextDouble()`. |
| `SplitMix64Rng.cs` | `SplitMix64Rng : IRng` — the SplitMix64 algorithm (Steele & Vigna 2014, BigCrush-pass), keyed by a single `ulong` counter. |

No `Log.cs` shim ships with this module. Neither source file calls into
any logging API — `RngKit` is plain, engine-free types with no I/O and
nothing worth logging. The Wave 1 contract asks every module to carry its
own shim so that *if* it logs, it doesn't reach for a shared dependency —
not that every module must log. Shipping a shim nothing calls would be
dead code.

## Install

The repository is private, so whoever installs it needs access to
`repo.billbert.co`.

As a submodule, if you want `git pull` to bring updates:

```bash
git submodule add git@repo.billbert.co:yalt/RngKit.git addons/RngKit
```

Or copy the folder into `res://addons/RngKit/`. There is no build step and no
dependencies, so a plain copy works exactly as well and is easier to edit in
place — which the porting caveats below assume you may want to.

If you already committed the folder inline, `git rm -r --cached addons/RngKit`
first; `git submodule add` refuses a path that is already in the index.

## Setup

1. Copy/clone this folder to `res://addons/RngKit/`.
2. There is no autoload and nothing to register in Project Settings —
   RngKit is a library of plain types, not a plugin.
3. Reference the types directly from your own scripts.

## API

```csharp
using RngKit;

IRng rng = new SplitMix64Rng(seed: 12345UL);
ulong u = rng.NextUlong();          // full [0, 2^64) range
int   i = rng.NextInt(10);          // unbiased [0, 10), rejection sampling + modulo
double d = rng.NextDouble();        // [0.0, 1.0), 53-bit precision

// Save:
ulong snapshot = rng.State;

// Load — a fresh instance resumes the exact sequence from the snapshot:
var resumed = new SplitMix64Rng(seed: 0UL); // seed is irrelevant once State is assigned
resumed.State = snapshot;
```

`SplitMix64Rng` is the named algorithm ("SplitMix64", Steele & Vigna 2014,
"Fast splittable pseudorandom number generators") so a consumer can reason
about its statistical properties (passes BigCrush) rather than treating it
as an opaque generator.

## Porting caveats

Engine-free — no `using Godot` in either source file, so it works in a
plain .NET assembly as well as inside Godot. `State` is a public get/set
`ulong`: snapshot it on save and assign it back on load to make a run
replayable. Seeding is the caller's job; a networked game wants one shared
seed distributed by the host.
