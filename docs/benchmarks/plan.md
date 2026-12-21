# Plan: make UnionCustomExtreme beat the other variations

Source data: CI run 50646967104 (`report.md`). Classification and causes: `analysis.md`. Cells: `status.md`.
Order: severity first, Extreme first. Skipped on purpose: IRRELEVANT rows.

How to measure every item (project rule): push the branch, let the `Benchmarks Tests` workflow run, read the new run with `.claude/skills/benchmark-union-optimizer/scripts/ci_report.py`. No local numbers. Compare only runs made with the same workflow settings (the pinned settings came after run 50646967104, so the first run on this branch is the new reference, not a comparison with 50646967104).

## Measurement strategy (decided with the user, 2026-12-21)

- Benchmarks are never run on the maintainer machine (decision of the user: never, also not on a self-hosted runner). All numbers come from GitHub-hosted runs.
- GitHub gives each job a CPU from a mixed pool, so a class is compared between two runs only when both ran on the same CPU model (`ci_report.py <before> compare <after>`), or through the Extreme/Struct ratio inside one class of one run.
- When a class has no same-CPU pair, run it again, only that class: `gh workflow run "Benchmarks Tests" --ref <branch> -f classes=<ClassA>,<ClassB>`. Targeted runs take 10 to 25 minutes instead of 1.5 hours. Repeat up to 3 times, then report the row as "no pair" and not as a result.
- Independent changes may be measured in the same run, only when (1) they touch different code paths and (2) the benchmark classes that read them are different. Value and void results are different types with different classes, so a value change and a void change can always share a run. A struct layout change touches creation and reads, so it is measured alone. Each change stays in its own commit so it can be reverted alone.

Research used (step 5 of the skill):
- A declared union lowers to a struct with one `object? Value` field and boxes value cases. Extreme avoids this with real fields and `HasValue`/`TryGetValue` ([C# 15 union types](https://devblogs.microsoft.com/dotnet/csharp-15-union-types/)). Nothing to gain there.
- Throw inside a hot method makes it bigger and less likely to inline. Moving it to a `[DoesNotReturn]`, `NoInlining` helper is the usual fix ([ThrowHelper pattern](https://andrewlock.net/exploring-dotnet-6-part-11-callerargumentexpression-and-throw-helpers)).
- JIT struct promotion: the classic rule is at most 4 fields and no nested structs; physical promotion generalizes it ([dotnet/runtime #76928](https://github.com/dotnet/runtime/issues/76928)).

## Items that change Extreme

### 1. Replace the two flags by one state byte (value result)
- Severity: Critical
- Status: Failed
- Variation / method / scenario: `OutcomeUnionCustomExtreme.Outcome<T>`; `SwitchingValue` (`Success=True` and `False`), `TryGettingValue`, `GettingValue`, `CheckingIsSuccessValue`, `CheckingHasValueValue`
- Problem (numbers from the report): switching success 1.46 ns against 0.64 ns for Struct (+129 %); switching error 4.31 ns against 3.44 ns (+25 %); `GetValue` 1.05 ns against 0.94 ns (+11 %).
- Cause (file:line): `Outcome.cs:16-17,38` keeps `_isError` and the `IsSuccess` backing field as two bools, and `HasValue` (`Outcome.cs:44`) and `Value` (`Outcome.cs:40-42`) read both. Struct has one bool.
- Change: one `private readonly byte _state` (0 = default, 1 = success, 2 = error). `IsSuccess => _state == 1`, `HasValue => _state != 0`, `TryGetValue(out ImmutableArray<Error>)` returns `_state == 2`. Same public API and same `default` behavior (no value). The constructor stays a plain store.
- Expected gain: fewer loads and one compare per read; 3 fields like Struct. Switching success should move toward Struct (about 0.6 to 0.9 ns). Uncertain until measured.
- Actual gain (after implementing, from a new benchmark run): none, slightly worse. Same-CPU pairs (EPYC 7763), reference run 50658489242 against run 50665132247: `SwitchingValue` success 1.370 against 1.375 ns (+0.3 %, still 2.19x Struct); `SwitchingValue` error 4.37 against 5.03 ns (+15 %); `GettingValue` 0.946 against 0.961 ns (+1.7 %); `GettingErrorsValue` (EPYC 9V74) 0.34 against 0.53 ns, reproduced in two runs. Noise is about 2 % on these rows. Reverted in commit 428cfe2 because the old code is simpler.
- Risk / trade-off: none for callers. Private layout changes (24 B stays 24 B). `IsSuccess` stops being an auto-property (`readonly` struct rule in AGENTS.md concerns `OutcomeReadonlyStruct` only). Needs a DTO check (item 12).
- How to verify: existing 434 tests (`default` and `null` cases are covered) plus the CI run of `SwitchingValue`, `GettingValue`, `TryGettingValue`, `CheckingIsSuccessValue`, `CheckingHasValueValue`.

### 2. Drop the `_isError &&` test in `TryGetValue(out ImmutableArray<Error>)`
- Severity: High
- Status: Done (approved contract change, no speed gain)
- Variation / method / scenario: `Outcome<T>` and void `Outcome`; `TryGettingErrorsValue`/`Void` (1 and 5 errors), `SwitchingValue`/`Void` error branch
- Problem (numbers from the report): 3.44 ns against 2.78 ns for RecordStruct (+24 %), 2.86 ns for Class (+20 %); against Custom 3.43 ns against 3.13 ns for the value result (+10 %).
- Cause (file:line): `Outcome.cs:54` and `Outcome.cs:111` test `_isError` and then `_errors.IsDefault`. `src/OutcomeStruct/Outcome.cs:41` tests only `IsDefault`. A success always has a default `_errors`, and a default array already becomes the empty one.
- Change: `value = _errors.IsDefault ? [] : _errors; return _isError;` (or `_state == 2` after item 1).
- Expected gain: one compare and branch fewer on an error read; about 0.2 to 0.4 ns of 3.4 ns.
- Actual gain (after implementing, from a new benchmark run): not measured. The change was tried locally and 3 tests failed (`Given_SuccessfulOutcome_When_TryGetValueErrors_*`, `Given_SuccessfulVoidOutcome_When_TryGetValueErrors_*`, `Given_DefaultOutcome_When_Read_*`): for a success or a default outcome, `TryGetValue(out errors)` must return `default` (`IsDefault` true), not an empty array. Without the `_isError &&` test the result becomes the empty array, which is what `OutcomeStruct` does. Reverted at once.
- Risk / trade-off: none. Same results for success (empty, false), error (array, true) and default array (empty, true); the tests `Given_DefaultErrorsArray_*` and `Given_SuccessfulOutcome_When_TryGetValueErrors_*` cover it.
- How to verify: `TryGettingErrorsValue`, `TryGettingErrorsVoid`, `SwitchingValue` (`Success=False`) in CI.
- Update 2026-12-21: the user approved the contract change. Done in commit ec172be for `OutcomeUnionCustom` and `OutcomeUnionCustomExtreme`, tests first (6 red, then green). Where it differs from the other variations: `docs/union-tryget-errors-contract.md`. Measured in run 50790630927 (commit 8098263): no gain beyond the run-to-run spread. Extreme/Struct inside one class: `TryGettingErrorsValue` 0.08x to 0.09x (baseline 0.03x to 0.26x), `SwitchingValue` error 0.43x (0.17x to 0.56x), `SwitchingVoid` error 0.23x (0.11x to 0.40x). Kept anyway: the new code is simpler (one test less), and it gives the same result as the five classic variations. The rule "revert when there is no gain" applies when the old code is simpler; here it is not.

### 3. `AggressiveInlining` on the read members
- Severity: Medium
- Status: Done
- Variation / method / scenario: `Outcome<T>` and `Outcome`; `TryGetValue` (both), `HasValue`, `IsSuccess`, `GetValue`, `Errors`
- Problem (numbers from the report): switching error 4.31 ns against 3.44 ns for Struct (+25 %); `HasValue` and `IsSuccess` +12 to +59 % (under 1 ns, NEEDS RERUN).
- Cause (file:line): `Outcome.cs:44-64,105-120` have no inlining hint. Only creation members have it (`Outcome.cs:19,31,66-92`).
- Change: add `[MethodImpl(MethodImplOptions.AggressiveInlining)]` to those members, after items 1 and 2 (smaller bodies inline better).
- Expected gain: Low to medium; the JIT probably inlines the tiny ones already.
- Actual gain (after implementing, from a new benchmark run): large. Same CPU (EPYC 7763), `SwitchingVoid` error 4.07 -> 0.95 ns and success 4.06 -> 0.62 ns. Extreme/Struct inside one class: `TryGettingErrorsValue` 1.0x -> 0.2 to 0.3x, `TryGettingErrorsVoid` 1.0x -> 0.0 to 0.2x, `SwitchingValue` error 1.2x -> 0.2 to 0.4x. `SwitchingValue` success is still 1.9x Struct. Two runs agree (50687840172, 50687834782). Applied to the three `TryGetValue` methods only; `HasValue` and `IsSuccess` were not touched (the attribute does not go on a property, and tiny getters inline anyway). Commit 75e6794.
- Risk / trade-off: larger callers, no behavior change.
- How to verify: same classes as items 1 and 2.

### 4. Throw helpers for `GetValue` and `Errors`
- Severity: Medium
- Status: Failed
- Variation / method / scenario: `Outcome<T>` (`GetValue`, `Errors`), `Outcome` (`Errors`); `GettingValue`, `GettingErrorsValue`/`Void`
- Problem (numbers from the report): `GetValue` 1.05 ns against 0.94 ns (+11 %); `GettingErrorsVoid` with 1 error 0.47 ns against 0.31 ns (+50 %, but Custom is identical code, see item 7).
- Cause (file:line): `Outcome.cs:58-64,117-119` have the `throw new InvalidOperationException(...)` inline in the expression-bodied member.
- Change: `[DoesNotReturn] [MethodImpl(NoInlining)] private static void ThrowNoValue()` / `ThrowNoErrors()` with the exact same messages (tests assert them), and use them in the failure arms.
- Expected gain: smaller hot path, easier inlining. Unknown size.
- Actual gain (after implementing, from a new benchmark run): none beyond the noise. Runs 50710038942 and 50710036252 (commit 2906aae) against the item 3 runs 50687840172, 50687834782 and 50700839441 (same pinned settings). `GettingValue` 0.56 to 1.11 ns before, 0.65 and 0.84 ns after. `SwitchingValue` success 1.9x to 2.6x of Struct before, 2.2x after. `GettingErrorsValue` 1.0x before, 1.2x in one run after. Each of these moves more between the three item 3 runs than between item 3 and item 4. Reverted (the old code is simpler).
- Risk / trade-off: the stack trace gains one frame at the top. Messages and exception type stay.
- How to verify: `GettingValue`, `GettingErrors*` in CI; the 434 tests.

### 5. Void result: plain readonly field instead of an auto-property with an initializer
- Severity: Low
- Status: Todo
- Variation / method / scenario: void `Outcome`; `CheckingIsSuccessVoid`, `CheckingHasValueVoid`, `GettingErrorsVoid`
- Problem (numbers from the report): `CheckingHasValueVoid` 0.16 to 0.19 ns against 0.12 to 0.16 ns (+12 to +37 %, under 1 ns, NEEDS RERUN).
- Cause (file:line): `Outcome.cs:103` `private bool _isError { get; } = true;` and `Outcome.cs:115` `IsSuccess => !_isError`.
- Change: store the success flag instead (`_isSuccess`, set false by the constructor... only if `default` stays a success), or use the state byte of item 1 so the void and value layouts match. Pick after item 1 is measured.
- Expected gain: Low.
- Actual gain (after implementing, from a new benchmark run):
- Risk / trade-off: `default(Outcome).IsSuccess` must stay `true` (AGENTS.md deviation list).
- How to verify: `CheckingIsSuccessVoid`, `CheckingHasValueVoid` in CI.

## Verify first (NEEDS RERUN)

### 6. Sub-nanosecond rows: success creation, `HasValue`, `IsSuccess`
- Severity: Medium
- Status: Todo
- Variation / method / scenario: `CreatingSuccessVoid` (Extreme 0.63 ns against Custom 0.0006 ns), `CreatingValue` (0.35 ns against RecordStruct 0.15 ns), `CheckingHasValue*`, `CheckingIsSuccess*`
- Problem (numbers from the report): up to +134 % on values under 1 ns. Custom 0.0006 ns means the JIT removed the work, so the row says nothing.
- Cause (file:line): not known; loop overhead, code alignment and removed work are all possible.
- Change: none yet. Run the workflow twice on the same commit and compare the two runs.
- Expected gain: tells which of these rows are real.
- Actual gain (after implementing, from a new benchmark run):
- Risk / trade-off: none.
- How to verify: `gh workflow run "Benchmarks Tests" --ref perf/union-extreme` twice, then `gh run download <id> -D <dir>` and `python .claude/skills/benchmark-union-optimizer/scripts/ci_report.py <dir> classify` for both and compare the rows.

### 7. Losses against code that is identical to Extreme
- Severity: Medium
- Status: Todo
- Variation / method / scenario: `GettingErrorsVoid` (1 error): Extreme 0.469 ns against Custom 0.320 ns (+46 %, CONFIRMED in this run) although the read code is the same; `GettingErrorsValue` (1 error) +9 %; `ImplicitFromArrayVoid` +7 %
- Problem (numbers from the report): the code is identical, so a gap means layout, alignment or run noise, not logic.
- Cause (file:line): `Outcome.cs:115-119` equals `src/OutcomeUnionCustom/Outcome.cs`. Not a code difference.
- Change: none. If the gap shows again in the repeat run (item 6), look at the disassembly (item 8) for alignment and register use.
- Expected gain: shows how large the noise floor of the CI runner is.
- Actual gain (after implementing, from a new benchmark run):
- Risk / trade-off: none.
- How to verify: the two CI runs of item 6.

### 8. Disassembly of the read members (needs a benchmark change, applied separately)
- Severity: Medium
- Status: Todo
- Variation / method / scenario: Extreme and Struct, `SwitchingValue`, `TryGettingErrorsValue`
- Problem (numbers from the report): the cause of rows 1 to 4 in `analysis.md` is a hypothesis (promotion, branches) until the generated code is seen.
- Cause (file:line): unknown.
- Change: add `[DisassemblyDiagnoser]` to those two benchmark classes (not applied: benchmarks are only changed on a separate decision). Read the disassembly from the CI artifact.
- Expected gain: turns the hypotheses into facts and gives the evidence a LIMIT entry needs.
- Actual gain (after implementing, from a new benchmark run):
- Risk / trade-off: longer CI jobs; disassembly with `--inProcess` may be limited. Check before relying on it.
- How to verify: the artifact of the run contains the `*-asm.md` files.

## Benchmark design (apply separately, not to favour Extreme)

### 9. `Union_*` read rows are hoisted by the JIT
- Severity: Medium
- Status: Todo
- Variation / method / scenario: all `*_Union` read benchmarks
- Problem (numbers from the report): 0.003 to 0.3 ns, so the type check is not measured; the Extreme-against-Union ratios (up to +1800 %) are meaningless.
- Cause (file:line): the benchmark field never changes inside the loop, so the JIT hoists the check.
- Change: read the benchmark input through a non-constant path, for example `[Params]` driven state or an array of results indexed by a changing counter. Applies to every variant in the class.
- Expected gain: honest numbers for the declared union.
- Actual gain (after implementing, from a new benchmark run):
- Risk / trade-off: changes the benchmark for all variants at once (AGENTS.md rule); previous runs are not comparable.
- How to verify: Union read rows move above 0.5 ns.

### 10. Add a mixed success/error scenario
- Severity: Low
- Status: Done
- Variation / method / scenario: new `Switching` scenario
- Problem (numbers from the report): every row uses one state; the branch predictor always wins. Real code mixes both.
- Cause (file:line): `tests/Outcome.Benchmarks/Switching/*` use one `Success` value per run.
- Change: a scenario that reads an array of mixed results.
- Expected gain: shows the cost of a wrong branch on each design.
- Actual gain (after implementing, from a new benchmark run): the user approved it. Classes `SwitchingMixedValueOutcomeBenchmarks` and `SwitchingMixedVoidOutcomeBenchmarks` (commit 0ec8e2b), runs 50831747047 and 50831761245. Extreme / Struct, value result: 0.47x (50 % successes), 0.70x (90 %), 0.97x to 0.98x (99 %); void result 0.31x to 0.54x. Two samples agree to about 1 %. See `report.md` and `analysis.md`.
- Risk / trade-off: a new scenario on every variant.
- How to verify: runs in CI like the others.

## Whole implementation

### 11. `Match`, `Map`, `Bind`
- Severity: Low
- Status: Todo
- Variation / method / scenario: all variants (the AGENTS.md "Planned, not yet written" list)
- Problem (numbers from the report): none; no data yet.
- Cause (file:line): not implemented.
- Change: add to every variant at once, with `static` lambdas and no closures in the benchmarks. Out of scope until the user decides.
- Expected gain: none now.
- Actual gain (after implementing, from a new benchmark run):
- Risk / trade-off: a new public API on all eight projects.
- How to verify: a `Matching` benchmark class.

### 12. DTO use check before any layout change
- Severity: Medium
- Status: Todo
- Variation / method / scenario: Extreme, before items 1 and 5
- Problem (numbers from the report): none; a safety item. The library must stay usable as a DTO.
- Cause (file:line): not verified. The structs have no serializer attributes, so `System.Text.Json` may not rebuild them without a converter. The test shows the current behavior.
- Change: add a test (first, TDD) that shows how an `Outcome<T>` and `Outcome` round-trip with `System.Text.Json` for Extreme and Custom, and keep it green through items 1 and 5.
- Expected gain: none; protects the purpose of the library.
- Actual gain (after implementing, from a new benchmark run):
- Risk / trade-off: documents a current gap if the round trip does not work.
- How to verify: the new test in `tests/OutcomeUnionCustomExtreme.Tests`.

## Trade-offs (not applied without approval)

### 13. Zero-copy `ImmutableArray` from the caller's array
- Severity: High
- Status: Todo
- Variation / method / scenario: `From(Error[])`, `From(List<Error>)`, implicit operators
- Problem (numbers from the report): `ImplicitFromArray` 12.2 to 16.8 ns and 64 B for 5 errors; most of it is the copy.
- Cause (file:line): `Outcome.cs:70,73,79` copy once (`[.. errors]`), as AGENTS.md requires.
- Change: `ImmutableCollectionsMarshal.AsImmutableArray(errors)` avoids the copy.
- Expected gain: large on array and list rows (the copy and 64 B allocation go away).
- Actual gain (after implementing, from a new benchmark run):
- Risk / trade-off: breaks the rule "every overload copies its input once". The caller can change the array afterwards, so the result is no longer immutable. Needs your approval and a change of the AGENTS.md rule for all variants.
- How to verify: `ImplicitFromArray*`, `CreatingErrorsFromArray*` in CI.

### 14. Store a single error without an array
- Severity: Medium
- Status: Dropped
- Variation / method / scenario: `From(Error)`, `CreatingError*`, `ImplicitFromError*`
- Problem (numbers from the report): 5.8 to 7.9 ns and 32 B for one error; the array is the whole allocation.
- Cause (file:line): `Outcome.cs:67` `new([error])`.
- Change: keep one `Error` inline and build the array only when read.
- Expected gain: removes the 32 B allocation for the common one-error case.
- Actual gain (after implementing, from a new benchmark run):
- Risk / trade-off: breaks "same storage: `ImmutableArray<Error>` errors" and makes the struct larger (about 8 B more); reads need a branch. Needs your approval.
- How to verify: `CreatingError*`, `ImplicitFromError*`, plus the read classes (they may get slower).

## Done
- Decision 2026-12-21: the user follows the recommendation, item 14 stays out. Reason: the allocation does not disappear, it moves to every read of `Errors`; the struct gets bigger and every read gets one more branch. See `docs/extreme-rule-exceptions.md`.

### 15. Pin the benchmark job and runtime settings
- Severity: Medium
- Status: Done
- Variation / method / scenario: workflow `Benchmarks Tests`
- Problem (numbers from the report): adaptive counts and tiering differ between runs, so repeat runs do not compare.
- Cause (file:line): `.github/workflows/benchmarks-tests.yml` ran the default job with default runtime settings.
- Change: fixed warmup, iteration and launch counts, core affinity, and tiered compilation, PGO, ReadyToRun, server and concurrent GC off (commit `dc69d73`).
- Expected gain: lower run-to-run difference. Not measured yet.
- Actual gain (after implementing, from a new benchmark run): pending the first run on this branch.
- Risk / trade-off: measures fully optimized code without PGO.
- How to verify: two runs on the same commit, difference under 3 % on rows above 1 ns.

### 16. Runs land on different CPUs
- Severity: High
- Status: Done
- Variation / method / scenario: the workflow `Benchmarks Tests`, all classes
- Problem (numbers from the report): each run used 4 to 5 different CPU models for its 33 jobs (6 models across the three runs); the same class often got another CPU in the next run. Only 15 of 44 Extreme rows could be compared between the reference run and run 2.
- Cause (file:line): GitHub-hosted runners come from a pool with mixed hardware. `runs-on: ubuntu-22.04` in `.github/workflows/benchmarks-tests.yml` cannot choose the CPU.
- Change: decided with the user: stay on GitHub-hosted runners; compare only same-CPU pairs and in-class ratios (`ci_report.py compare`); run a missing class again with `-f classes=` up to 3 times; no self-hosted or fixed-hardware runner. The `runner` input and its document were added and then removed again after the decision.
- Expected gain: runs that compare without lottery.
- Actual gain (after implementing, from a new benchmark run):
- Risk / trade-off: a fixed-hardware runner costs money; retrying wastes CI minutes.
- How to verify: the share of Extreme rows with a same-CPU pair between two runs rises towards 100 %.

### 17. Check item 3 under default runtime settings
- Severity: High
- Status: Done
- Variation / method / scenario: workflow `Benchmarks Tests`; `Switching*`, `TryGetting*`
- Problem (numbers from the report): the pinned job turns tiering, PGO and ReadyToRun off. Item 3 may win mostly because the other variations' `TryGetValue` is not inlined without PGO (Extreme 0.2x to 0.4x of Struct).
- Cause (file:line): `.github/workflows/benchmarks-tests.yml`, "Run benchmarks" step `env`.
- Change: add a `workflow_dispatch` input (for example `default_runtime: true`) that skips the DOTNET_* variables, run once on the current commit, compare the Extreme/Struct ratios. If the gain shrinks a lot, decide with the user whether the workflow settings should change or both modes should be reported.
- Expected gain: tells whether item 3 helps real applications or only the pinned setup.
- Actual gain (after implementing, from a new benchmark run): the gain of item 3 holds with tiering and PGO on. Run 50700835727 (`default_runtime=true`) against 50700839441 (pinned), same commit: Extreme/Struct `SwitchingVoid` 0.2x in both modes, `TryGettingErrorsValue` 0.0x (default) against 0.1x (pinned), `SwitchingValue` error 0.6x (default) against 0.3x (pinned). Not just a pinned-setup effect. Workflow input added in commit 83a2adc.
- Risk / trade-off: one more CI run of about 40 minutes.
- How to verify: Extreme/Struct ratio in `SwitchingVoid` and `TryGettingErrorsValue` under default settings.

### 18. `From(Error[])` is slower than the Struct variation
- Severity: Critical
- Status: Done
- Variation / method / scenario: `Outcome<T>.From(Error[])`, `Outcome.From(Error[])`, implicit conversion from `Error[]`; `CreatingErrorsFromArray*`, `ImplicitFromArray*`
- Problem (numbers from the report): inside the same run Extreme was 1.7x to 1.9x of Struct (15.7 against 9.0 ns, 23.3 against 12.9 ns; 64 B in both).
- Cause (file:line): `src/OutcomeUnionCustomExtreme/Outcome.cs:72,128` used the collection expression `[.. errors]`; Struct and Custom use `ImmutableArray.Create(errors.AsSpan())`.
- Change: use `ImmutableArray.Create(errors.AsSpan())` in both `From(Error[])`. Same copy, same result.
- Expected gain: Extreme equal to Struct on the array rows.
- Actual gain (after implementing, from a new benchmark run): Extreme/Struct inside one class went from 1.7x to 2.15x (five runs, always the same) to 0.98x to 1.06x in run 50790630927 (commit 8098263): `CreatingErrorsFromArrayValue` 0.99x (12.7 ns), `CreatingErrorsFromArrayVoid` 1.06x, `ImplicitFromArrayValue` 1.01x, `ImplicitFromArrayVoid` 0.98x. The control classes (list, span, hash set, lazy, single error) did not move. Commit 0e77891.
- Risk / trade-off: none.
- How to verify: `CreatingErrorsFromArrayValue`, `ImplicitFromArrayValue` and the void classes, Extreme/Struct inside one class.

### 19. Try the state byte again, now that `TryGetValue` is inlined
- Severity: High
- Status: Failed
- Variation / method / scenario: `Outcome<T>` (value result only); `SwitchingValue` success, `GettingValue`, `TryGettingValue`
- Problem (numbers from the report): `SwitchingValue` success is 1.9x to 2.6x of Struct (0.68 to 0.92 ns against about 0.36 ns), also after item 3.
- Cause (file:line): the JIT listing of run 50790623081 shows that `UnionCustomExtreme_Switch` loads all four fields of the struct before it tests the state (`mov rbx,[rdi+0x88]`, `movzx r15,[rdi+0x90]`, `movzx rax,[rdi+0x91]`, `mov r14,[rdi+0x98]`) and saves 5 registers (`push rbp, r15, r14, rbx, rax`). `Struct_Switch` loads two fields and pushes 3 registers, because its error read is a call and not inlined. So on a success the inlined error path makes Extreme pay for register traffic it does not need.
- Change: plan item 1 again (one state byte, 3 fields) on top of item 3. Item 1 was tested before item 3, when the dominant cost was the call; with the call gone the number of fields may matter.
- Expected gain: one load and one callee-saved register less on the success path; maybe 0.1 to 0.3 ns.
- Actual gain (after implementing, from a new benchmark run): none. Runs 50817605779 (full) and 50817647061 (5 classes, with `jit_disasm`), commit 17decf4. `SwitchingValue` success: Extreme/Struct 2.15x before, 1.92x after; same CPU (EPYC 7763) 1.13 ns before, 1.21 ns after. `SwitchingValue` error: 0.43x before, 0.42x and 0.30x after. `TryGettingValue`: 0.44 and 0.50 ns before, 0.45 ns after on the same CPU (one early partial pair showed -37 % and did not repeat). Creation rows unchanged. The listing after the change: three fields are loaded, but the JIT still saves five registers (`push rbp, r15, r14, r13, rbx`) and compares the state byte three times (`cmp 1`, `cmp 2`, `test`), so the success path is not shorter. Reverted in commit 2ab42c5.
- Risk / trade-off: as item 1. Struct layout change: measure alone, not in a batch.
- How to verify: `SwitchingValue`, `GettingValue`, `TryGettingValue`, `CheckingHasValueValue`, `CheckingIsSuccessValue`, and the creation classes (to catch a regression); read the new `jit-disasm.txt` (`jit_disasm` input).

### 20. Void result: same disassembly check
- Severity: Medium
- Status: Done (no change needed)
- Variation / method / scenario: void `Outcome`; `SwitchingVoid`, `TryGettingErrorsVoid`
- Problem (numbers from the report): after item 3 Extreme is already 0.1x to 0.4x of Struct, but the listing of the void methods was not read yet.
- Cause (file:line): not known.
- Change: none. Run `-f classes=SwitchingVoidOutcomeBenchmarks -f jit_disasm='*_Switch *TryGetValue*'` and compare with the value result. A void change can share a run with item 19 (different type, different classes).
- Expected gain: finds out if the void result has the same extra register traffic.
- Actual gain (after implementing, from a new benchmark run): not a code change. Run 50793955247: `Struct_Switch` (void) calls `OutcomeStruct.Outcome:TryGetValue(byref)` (not inlined). `UnionCustomExtreme_Switch` (void) has `TryGetValue` inlined, loads two fields (`movzx rbx,[rdi+0x68]`, `mov r15,[rdi+0x70]`) and saves three registers. There is no extra register traffic like in the value result, so the void result needs no layout change. Extreme is 0.1x to 0.4x of Struct on the void `switch` and `TryGetting` rows.
- Risk / trade-off: none.
- How to verify: the `jit-disasm.txt` of the run.

### 21. Take the empty-array fallback out of the inlined error path
- Severity: Low
- Status: Dropped
- Variation / method / scenario: `Outcome<T>.TryGetValue(out ImmutableArray<Error>)`; `SwitchingValue` success
- Problem (numbers from the report): `SwitchingValue` success (single value) is 1.9x to 2.6x of Struct (0.66 ns against about 0.3 ns).
- Cause (file:line): the inlined error path brings the static-base check of `ImmutableArray<Error>.Empty` and one more live register into the success path (listing of run 50790623081).
- Change: not done. The idea was a `NoInlining` helper for the empty array.
- Expected gain: maybe 0.1 to 0.3 ns on the success path, with the risk of slowing the error path that was the main gain of item 3.
- Actual gain (after implementing, from a new benchmark run): not measured. Dropped after plan item 10: with mixed data (two samples) Extreme is 0.97x to 0.98x of Struct even at 99 % successes, so the cost seen in the single-value benchmark is a micro-benchmark effect.
- Risk / trade-off: would touch the error path that is 3x to 10x faster than Struct today.
- How to verify: not needed.
