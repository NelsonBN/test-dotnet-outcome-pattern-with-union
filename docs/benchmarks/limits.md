# Limits: cases where no further improvement is possible

A case is here only with proof: at least 3 techniques evaluated, evidence that the code is at the floor, and a plain reason.

### 1. GettingValue (value result): Extreme against Struct and the other variations
- Variation / method / scenario: `GettingValueOutcomeBenchmarks`, `UnionCustomExtreme_GetValue` against `Struct_GetValue` and the other variations.
- Current result (numbers): Extreme 0.56 to 1.11 ns across seven pinned CI runs (the CPU changed between runs); Struct is about the same inside each run (Extreme/Struct 0.8x to 1.2x; one run showed 1.9x). 0 B allocated.
- Why this cannot be improved (3-6 short sentences, plain English): The method does three things: test one byte, load one reference, return it. The JIT produced exactly the same instructions for Extreme and for Struct (listing below), so there is no code left to remove. The throw is in a cold block that the success path never runs. The numbers differ from run to run only because of the machine and the code alignment, not because of the code. Nothing in the library can make a three-instruction read faster.
- Techniques tried or evaluated (each with result or reason):
  - One state byte instead of two flags (plan item 1): measured in CI, no gain (0.946 against 0.961 ns on the same CPU).
  - Throw helper in a `NoInlining` method (plan item 4): measured in CI, no gain (0.56 to 1.11 ns before, 0.65 and 0.84 ns after).
  - `AggressiveInlining` on `GetValue`: not needed. The disassembly shows `GetValue` is already inlined into the benchmark method (no `call` instruction remains), so the hint changes nothing.
- Evidence that this is the floor (disassembly lines, numbers): CI run 50790623081, `jit-disasm.txt`. Both methods are `push rbx; add rdi, N; cmp byte ptr [rdi+K], 0; je cold; mov rax, [rdi]; pop rbx; ret`. The only differences are the field offsets (`+0x08` against `+0x09`) and the struct offset in the class (48 against 128). The cold path is the same `new InvalidOperationException` and `CORINFO_HELP_THROW`. 0 B allocated.
- Who beats Extreme here and by how much (or "none"): none beyond the run-to-run noise (about 2 % on the same CPU).
- What would change this conclusion (new .NET version, API, hardware): a JIT that removes the `push rbx` frame in a leaf method, or a benchmark change that makes the read less trivial, or a new .NET version that compiles the cold throw block differently.
