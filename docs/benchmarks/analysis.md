# Analysis: why UnionCustomExtreme loses

Source: CI run 50646967104 (PR #5). Numbers are in `report.md`, cells in `status.md`, fixes in `plan.md`.
One run per class on a shared AMD EPYC 7763 runner, default job. Every statement below is a single-run result unless it says otherwise.

## Summary

- Extreme is the same code as `UnionCustom` plus `AggressiveInlining` on the creation members and collection expressions in `From(...)`. Its reads (`IsSuccess`, `TryGetValue`, `GetValue`, `Errors`) are identical to Custom's, so differences from Custom on read paths are layout or alignment noise, not a code difference.
- On creation Extreme is the fastest in 10 of 20 error-creation rows (`CreatingError*`, `CreatingErrorsFrom*`, `ImplicitFrom*`). It wins most array, list and span rows (for example list/value 7.17 ns against 8.54 ns for Custom). Allocations are equal in every row.
- Extreme loses on read paths against the plain structs and classes. This is shared with Custom. The real, confirmed losses are `switch` consumption and `TryGetValue(out ImmutableArray)` (1 to 4 ns scale). The sub-nanosecond rows (`HasValue`, `IsSuccess`, success creation) are at the measurement floor and need a rerun before anyone acts on them.
- 44 scenario rows times 7 other variants give 308 comparisons. Extreme was not faster in 126 of them: 38 IRRELEVANT, 52 NEEDS RERUN, 36 CONFIRMED. So `status.md` has 220 WINS (faster, equal or IRRELEVANT) and 88 CONTINUE.

## Update after plan item 3 (runs 50687840172 and 50687834782)

Marking the three `TryGetValue` methods with `AggressiveInlining` removed most of the read-path losses: `SwitchingVoid` 4.07 -> 0.95 ns (error) and 4.06 -> 0.62 ns (success) on the same EPYC 7763, and Extreme is now 0.1x to 0.4x of Struct on `Switching*` (error) and `TryGetting*`. So R3 (no inlining hint) was the real cause for these rows, and R1 and R2 were not. What is still open: `SwitchingValue` success (1.9x Struct), `GettingValue` and `GettingErrors*` (about 1.0x), and the sub-nanosecond `Checking*` rows. The check under the default runtime settings (tiering and PGO on, plan item 17, runs 50700835727 and 50700839441) shows the gain holds: Extreme stays 0.0x to 0.6x of Struct on the error and `switch` paths, only a bit less on `SwitchingValue` error (0.6x against 0.3x).

## Disassembly (run 50790623081, input `jit_disasm`)

The runtime printed the code it generated for `SwitchingValue` and `GettingValue` (pinned settings, so each method is compiled once, fully optimized). Findings:

- `Struct_Switch` calls `OutcomeStruct.Outcome<__Canon>.TryGetValue(byref)`: that method was **not inlined** (there is a `call` and a separate listing, and the store of the array into the out parameter uses a GC write barrier, `CORINFO_HELP_CHECKED_ASSIGN_REF`). The same is true for RecordStruct, ReadonlyStruct, Class, RecordClass and UnionCustom. Extreme has no separate `TryGetValue` listing at all: item 3 inlined it everywhere. That is why Extreme is 0.1x to 0.4x of Struct on the error paths.
- On a success, `UnionCustomExtreme_Switch` is slower than `Struct_Switch` for a different reason: the inlined error path makes the JIT load all four fields at the start and save 5 registers (`push rbp, r15, r14, rbx, rax`), while Struct loads two fields and saves 3. Plan item 19 tries to reduce the fields again now that the call is gone.
- After plan item 19 (one state byte, three fields, runs 50817605779 and 50817647061): the listing shows three field loads, but the JIT still saves five registers and compares the state byte three times, and the measurements did not change. The field count is not the cause; R2 is rejected twice (items 1 and 19). The extra register traffic comes from inlining the whole error path (the static-base check for `ImmutableArray<Error>.Empty`, the array length load) into the same method as the success path.
- `GettingValue`: the instruction sequence of Extreme and Struct is identical (`push rbx; add rdi; cmp byte; je; mov rax; pop rbx; ret`). The remaining differences in the CI numbers are not code. This case is in `limits.md` (item 1).

## Update after plan items 2, 18 and 20 (runs 50790630927 and 50793955247)

- **R5 (new): `From(Error[])` used a collection expression.** In five runs the array rows were 1.7x to 2.15x of Struct. Changing `[.. errors]` to `ImmutableArray.Create(errors.AsSpan())` brought them to 0.98x to 1.06x (item 18). The controls did not move.
- **R1 (the extra `_isError &&` test), after the contract change:** removing it (item 2) gave no gain beyond the spread. The test was not the cost; the cost of the error paths was the call (item 3). R1 is rejected as a speed cause.
- **Void result:** the JIT listing (run 50793955247) shows `TryGetValue` inlined with two fields loaded and three registers saved, so the void result does not have the extra register traffic of the value result (item 20: no change needed).

## Update after plan item 10 (mixed successes and errors, runs 50831747047 and 50831761245)

The pure-success `SwitchingValue` benchmark showed Extreme at 1.9x to 2.6x of Struct (about 0.66 ns against 0.3 ns). That benchmark reads the same value on every call, so the JIT can hoist work and the Struct row is often folded under 0.3 ns. With a realistic mix (1024 results, fixed seed, two independent samples that agree to about 1 %), Extreme is **0.47x of Struct at 50 % successes, 0.70x at 90 % and 0.97x to 0.98x at 99 %**. In the void result it is 0.31x to 0.54x. So the cost of the success path seen in the single-value benchmark does not show up in a loop over mixed data, and even at 99 % successes Extreme is level with Struct. Decision: the `switch` success path of the value result is not worth more optimization (plan item 21, Dropped).

## Classification rules

- IRRELEVANT: the difference is under the noise (Error or StdDev) or under 3 % of Mean, and allocations are equal.
- NEEDS RERUN: the evidence is weak (Error over 5 % of Mean, difference under 2 times the noise) **or both values are under 1 ns**. Under 1 ns the loop overhead and code alignment dominate, and one run cannot confirm a loss.
- CONFIRMED: above 1 ns, the difference is larger than twice the noise, and the Error is under 5 % of Mean. "Confirmed" here means clear in this run. The repeat run is still the proof (step 9 of the skill).

## Scenarios ranked by how badly Extreme loses (real, above 1 ns first)

| # | Scenario | Extreme | Best other | Delta | Class |
|---|---|---|---|---|---|
| 1 | Switching value, `Success=True` | 1.46 ns | Struct 0.64 ns | +129 % | CONFIRMED |
| 2 | Switching value, `Success=False` | 4.31 ns | Struct 3.44 ns | +25 % | CONFIRMED |
| 3 | TryGetting errors void, 1 and 5 errors | 3.44 ns | RecordStruct 2.78 ns | +24 % | CONFIRMED |
| 4 | TryGetting errors value, 1 and 5 errors | 3.42 ns | Custom 3.13 ns | +10 % | CONFIRMED |
| 5 | Getting value | 1.05 ns | Struct 0.94 ns | +11 % | NEEDS RERUN |
| 6 | Getting errors void, 1 error | 0.47 ns | ReadonlyStruct 0.31 ns | +50 % | CONFIRMED against identical code (see 7) |
| 7 | Creating value (success) | 0.35 ns | RecordStruct 0.15 ns | +134 % | NEEDS RERUN (under 1 ns) |
| 8 | `HasValue`, `IsSuccess` (value and void) | 0.14 to 0.19 ns | Struct 0.10 to 0.14 ns | +12 to +59 % | NEEDS RERUN (under 1 ns) |
| 9 | Creating success void | 0.63 ns | Custom 0.0006 ns | n/a | NEEDS RERUN (JIT removed Custom's work) |

Against `Union` (the declared union) Extreme shows large ratios on reads (for example 3.44 ns against 0.31 ns, TryGetting errors void). That is not a real loss to chase: the declared union holds the boxed array and the `is` check is hoisted out of the benchmark loop (0.003 to 0.3 ns, see Benchmark review).

## Root causes

### R1. Two flags, one extra branch on every error read (rows 1 to 4)

- `src/OutcomeUnionCustomExtreme/Outcome.cs:54`: `value = _isError && _errors.IsDefault ? [] : _errors;` tests `_isError` and then `_errors.IsDefault`. `src/OutcomeStruct/Outcome.cs:41` tests only `_errors.IsDefault` and returns `!IsSuccess`.
- The test looks redundant but it is not: for a success or a default outcome the result must stay `default` (the tests assert `IsDefault`), and only an error with a default array becomes empty. `OutcomeStruct` returns an empty array in the success case, a different contract. So dropping the test changes behavior (plan item 2, Dropped).
- The result is one more compare and branch on a path that costs 3 to 4 ns, and a larger method that the JIT inlines less often.

### R2. Four fields where three would do (rows 1, 2, 5) - REJECTED by a CI test

- `Outcome.cs:16-17,38`: Extreme stores `_value`, `_errors`, `_isError` and the backing field of `IsSuccess`. Success and error state are two separate bools (`IsSuccess`, `_isError`) that are never both true.
- `OutcomeStruct` stores `_value`, `_errors` and one bool (3 fields). The classic JIT promotion allows at most 4 fields and does not promote nested structs; the newer "physical promotion" removes both limits ([dotnet/runtime #76928](https://github.com/dotnet/runtime/issues/76928)). Whether .NET 11.0.1 still loses the promotion for Extreme (4 fields plus the nested `ImmutableArray`) is not known. This hypothesis was tested (plan item 1, one state byte, three fields) and rejected: success `switch` stayed at 1.37 ns (2.19x Struct) and the error paths got slower. The gap to Struct is not the number of fields. The disassembly (plan item 8) is the next step to find the real cause.
- `HasValue` (`Outcome.cs:44`) reads both flags: `IsSuccess || _isError`.

### R3. Read members are not marked for inlining and throw inline (rows 1, 2, 5) - inlining part CONFIRMED (item 3), throw part REJECTED (item 4: no gain)

- `AggressiveInlining` is on constructors, `From(...)` and the implicit operators only (`Outcome.cs:19,31,66-92`). `TryGetValue`, `GetValue`, `Errors`, `HasValue` and `Value` have none.
- `GetValue` (`Outcome.cs:58-60`) and `Errors` (`Outcome.cs:62-64`) contain `throw new InvalidOperationException(...)` inside the method. That makes the method bigger and the JIT weighs a `throw` against inlining. A `[DoesNotReturn]` throw helper keeps the hot path small.

### R4. Void struct reads `_isError` through a property (void rows)

- `Outcome.cs:103`: `private bool _isError { get; } = true;` is an auto-property with an initializer, so success is `default` (flag false). It works, but it is a property backing field set in the constructor, and `IsSuccess => !_isError` negates it on every read. This is only a layout and instruction-count question; it needs the disassembly.

### Not a cause (checked)

- Boxing: none. Extreme has real fields, nothing is stored in `object?` (the `Value` property boxes only when called, and no benchmark calls it).
- Allocations: equal in every row against Custom and below the classes (0 B on reads, 32 B for one error, 64 B for five).
- Virtual calls, closures, delegates: none in Extreme. `readonly struct` is already used. `in` passing is not relevant (the benchmarks read fields).
- Exceptions: only on wrong-state access, never on a benchmarked path.

## Review of the benchmarks

- **Hoisting and dead-code removal.** `Union_*` reads show 0.003 to 0.3 ns: the JIT hoists the type check on a field that never changes between loop iterations. Rows with Mean under 0.3 ns carry no information. A fix is not applied here (the rule: no benchmark change that favours Extreme; fixes go through `plan.md` first), see plan item 9.
- **Input set.** The success rows use one `FakeModel` and the error rows one fixed array, so the branch predictor sees one pattern. A real service sees both. Plan item 10 proposes adding a mixed-state scenario.
- **Job settings.** The run used the default adaptive job. Adaptive counts differ between runs, so a repeat run is not strictly comparable. The workflow now pins the counts and the runtime knobs (commit `dc69d73`). This run predates that change.
- **Baseline.** `UnionCustom_*` is the baseline and is the same code as Extreme on reads. The baseline is fair for its purpose (cost of boxing) but it cannot tell Extreme apart on reads. Extreme is better compared with the plain structs.
- **Coverage.** `MemoryDiagnoser`, `RankColumn` and the orderer are present in all classes. `Match`, `Map` and `Bind` are not benchmarked (they do not exist yet).
- **Runner.** The CPU is the same in this run (EPYC 7763) in all 33 jobs, so classes are comparable inside this run.
