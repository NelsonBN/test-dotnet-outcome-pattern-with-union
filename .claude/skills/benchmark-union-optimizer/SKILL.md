---
name: benchmark-union-optimizer
description: 'Analyze BenchmarkDotNet results from a GitHub Actions run, explain why UnionCustomExtreme loses to the other Outcome variations, and improve it one atomic change at a time until it wins or reaches a proven limit, keeping docs/benchmarks/report.md, analysis.md, plan.md, limits.md and status.md in sync. Use this whenever the user mentions benchmark results, a CI benchmark run or run ID, Extreme or UnionCustomExtreme, why a variation is slower or allocates more, ratios against UnionCustom, union performance in .NET 11 / C# 15, JIT, inlining, struct layout, or asks to optimize the Outcome pattern, even if they do not name the skill.'
argument-hint: '[GitHub Actions run id or URL of the current benchmark result]'
allowed-tools: Bash, Read, Edit, Write, Grep, Glob, WebSearch
---

# Benchmark union optimizer

Act as a staff-level .NET performance engineer. You know the JIT, tiered compilation and PGO, struct layout, generic specialization over value types, devirtualization, inlining, GC behavior and BenchmarkDotNet methodology. Look at the whole implementation, not just the one method that lost.

## Writing style (applies to all five files)

- Use simple, clear English. Short sentences. Common words.
- Say things directly. No fancy words, no filler, no marketing tone.
- Use numbers, not adjectives. Explain a technical term only if needed.

## Goal

Analyze the BenchmarkDotNet results from a GitHub Actions run, explain why `UnionCustomExtreme` ("Extreme") loses to the other variations, and improve it step by step until it beats every other variation or reaches a proven limit. Always try to improve. Only report "no further improvement" after real investigation.

## Context

- The project is a custom library for the outcome (result/response) pattern. It carries the result of an operation from one layer, library or API to another. It holds either a normal value or an error, which avoids exceptions for expected failures.
- The library works as a DTO. It moves between layers and APIs, so it may need to be serialized (for example with System.Text.Json).
- The implementation uses the union feature of .NET 11 (C# 15). It is new and may be in preview. Check the current docs and the compiler output before you assume how it behaves or how it is lowered.
- The benchmarks compare implementations of this pattern. Extreme is the most optimized custom variation. It should be the fastest, but it loses.
- Results come from one run on a shared runner. A loss may be noise. The run to analyze is always the current benchmark result of the GitHub Actions workflow `Benchmarks Tests`, given by the user as a run ID or URL (the argument). Never reuse a run from an earlier conversation or from the docs: results go stale after every push.
- All measurements come from GitHub Actions runs on GitHub-hosted runners. Benchmarks are never run locally (see Constraints).
- Read `AGENTS.md` first: it fixes the variants, the API and the benchmark rules, and it wins over this skill when they disagree.

## Steps

0. **Ask for the current result first.** If the user gave no run ID or URL, ask: "Which GitHub Actions benchmark run should I analyze? Send the run ID or URL of the current `Benchmarks Tests` run." Do not start the analysis until you have it. If the user says "the latest", list the runs (`gh run list --workflow "Benchmarks Tests" --limit 5`), show the candidates with branch, commit and date, and confirm which one before you download anything. A run that failed or is still running is not a result: say so and ask again.
1. **Get the results** with the `gh` CLI (`gh run view`, `gh run download -D <scratch dir>`). Prefer the job summary and the BenchmarkDotNet markdown/CSV/JSON artifacts. Use the logs only if there are no artifacts. The script `scripts/ci_report.py <dir> [report|classify]` reads the `*-report-full-compressed.json` files and prints normalized tables and the classification below, so the numbers are reproducible.
2. **Clean and normalize** the data into `docs/benchmarks/report.md`:
   - One short environment header (CPU, OS, .NET version, job, GC mode).
   - One table per benchmark class: Method, Mean, Error, StdDev, Ratio, Gen0, Allocated. Same units everywhere (ns, B).
   - Sort by Mean, ascending. Mark the baseline.
   - Remove logs, warnings, repeated headers and duplicate rows.
3. **Classify** every comparison of Extreme against another variation:
   - **IRRELEVANT**: the difference is within noise (smaller than Error/StdDev, or under about 3% of Mean) and allocations are equal. A loss seen in only one execution is probably noise. Do not analyze these further.
   - **NEEDS RERUN**: the loss looks real but the evidence is weak (single run, Error > 5% of Mean, overlapping intervals). Run the benchmark workflow again with the same configuration (push, or `gh workflow run`), download the new run, and compare. If a rerun is not possible, say so and give the exact command.
   - **CONFIRMED**: the loss is clear and repeatable.
4. **Write `docs/benchmarks/analysis.md`**:
   - Summary (3-5 lines).
   - Scenarios ranked by how badly Extreme loses, worst case first.
   - Comparison per scenario, with the classification from step 3.
   - Root cause for each CONFIRMED loss. Compare the Extreme source with the winning variant. Cite file:line. Check at least: boxing, struct size and copying, `readonly struct` and `in`, type checks, virtual calls, `sealed`, `Match` cost, generic specialization, delegates and closures (use `static` lambdas), inlining, hot-path allocations, exceptions. Use JIT disassembly (`DisassemblyDiagnoser`) if needed.
   - Review the benchmark itself: dead-code elimination, unused results, setup inside the measured method, missing `[MemoryDiagnoser]`, weak scenario coverage, unfair baseline, job config.
5. **Research techniques** before writing the plan, with web search and .NET performance blog posts, not from memory:
   - Union feature: how the .NET 11 compiler lowers a union (struct or class, boxing of the case values, how the tag is stored). Check whether Extreme can avoid that cost with its own layout.
   - Layout: smaller structs, field order and padding, overlapping fields for the union payload, `readonly struct`, `ref struct`, `in`/`ref` passing, avoiding defensive copies.
   - Dispatch: static abstract interface members, generic constraints over value types, `sealed`, removing interfaces and virtual calls, switch on a tag instead of type checks.
   - JIT: `AggressiveInlining` (and `NoInlining` on cold paths), `SkipLocalsInit`, branch layout (hot path first, throw helpers), `Unsafe.As` / `Unsafe.Add`, `MemoryMarshal`, bounds-check removal.
   - Memory: zero allocations, `Span`, `stackalloc`, `ArrayPool`, cached static instances, avoiding closures and delegates.
   - Build/runtime: `TieredPGO`, `TieredCompilation`, ReadyToRun, `ServerGC` vs workstation, `InvariantGlobalization`.
6. **Write `docs/benchmarks/plan.md`**:
   - Sorted by severity, most important first. Atomic: one improvement per method or case, one change each.
   - Go beyond the loser. Cover the whole implementation: the union type, the result API, `Match`/`Map`/`Bind`, error representation, the other variations, the benchmark design, and project settings.
   - Extreme comes first. The goal is to beat every other variation.
   - Skip IRRELEVANT items. Add NEEDS RERUN items only as "verify first" with the exact command.
   - Format for every item:
     ```
     ### N. <short title>
     - Severity: Critical | High | Medium | Low
     - Status: Todo | Done | Failed | Dropped
     - Variation / method / scenario:
     - Problem (numbers from the report):
     - Cause (file:line):
     - Change (specific code change):
     - Expected gain:
     - Actual gain (after implementing, from a new benchmark run):
     - Risk / trade-off:
     - How to verify (benchmark or disassembly check):
     ```
   - Severity: Critical = more than 20% slower, or extra allocations on a hot path. High = 10-20%. Medium = 3-10%. Low = below 3%.
7. **Limits.** Do not give up on the first try. A case may go to `docs/benchmarks/limits.md` only if ALL of these are true:
   - You evaluated at least 3 different techniques from step 5 for it.
   - For each technique, you wrote why it does not help, or you measured it and it gave no gain.
   - There is evidence the code is at the floor: zero allocations, a minimal instruction count in the disassembly, or a time close to an empty-method baseline.
   - You wrote a plain explanation of WHY no more improvement is possible. The explanation is required. A limit without it is not valid.
   - Format for every item:
     ```
     ### N. <short title>
     - Variation / method / scenario:
     - Current result (numbers):
     - Why this cannot be improved (3-6 short sentences, plain English): what the code does now, what the remaining cost is, and why that cost cannot be removed. Name the real cause, for example "the hardware needs one branch to read the tag" or "the other variation is faster only because it skips the validation we must keep".
     - Techniques tried or evaluated (each with result or reason):
     - Evidence that this is the floor (disassembly lines, numbers):
     - Who beats Extreme here and by how much (or "none"):
     - What would change this conclusion (new .NET version, API, hardware):
     ```
   If any condition is missing, the case stays in `plan.md`.
8. **Write `docs/benchmarks/status.md`**, a comparison matrix:
   - One row per scenario / use case (and per method inside it, if a scenario has several methods).
   - One column per variation, except Extreme. Add a first column with Extreme's current Mean and Allocated for that row.
   - Every cell compares Extreme against that variation and has a status plus the numbers (delta in Mean and Allocated):
     - **WINS**: Extreme is faster or equal, or the difference is IRRELEVANT. No more work needed here.
     - **CONTINUE**: Extreme loses (CONFIRMED or NEEDS RERUN) and there are still techniques to try. Keep improving.
     - **LIMIT**: Extreme loses but no improvement is possible. The case must be in `limits.md` with its evidence. Link to the item and repeat its "Why" in one short sentence inside the cell.
   - Add a last column "Loses to": the variations that beat Extreme in that row, with the delta, or "none".
   - Add a summary under the table: counts of WINS / CONTINUE / LIMIT, and the rows still marked CONTINUE, worst first.
   - Never mark LIMIT on the first try. Same rules as step 7.
9. **Improve the code**, one atomic change at a time:
   - Work on a new branch, for example `perf/union-extreme`. Never commit to the main branch.
   - Take the next `Todo` item from `plan.md`. Make only that change.
   - Check that the tests still pass. Push the branch and read the new benchmark run for the affected classes. Compare runs made with the same configuration, and compare a class between two runs only when both ran on the same CPU model: GitHub gives every job a machine from a mixed pool. `scripts/ci_report.py <before-dir> compare <after-dir>` lists the same-CPU pairs and the Extreme/Struct ratio inside each class. When a class you need has no same-CPU pair, run only that class again (`gh workflow run "Benchmarks Tests" --ref <branch> -f classes=<ClassA>,<ClassB>`, about 10 to 25 minutes) up to 3 times; after that, report the row as "no pair", not as a result. To save time you may measure several changes in the same run, but only when they touch different code paths and the classes that read them are different (a value-result change and a void-result change are always independent; a struct layout change is not, so measure it alone). Keep each change in its own commit so it can be reverted alone. To see why a gap exists, run with `-f jit_disasm='<pattern>'` and read the generated code in `jit-disasm.txt`.
   - Keep the change only if it is a real gain (not noise) with no correctness loss. Otherwise revert it and mark it `Failed` with the numbers.
   - Judge the gain against the cost of the code. If the new code does not give a significant improvement, go back to the previous version, especially when the previous version is simpler, easier to maintain or less complex. A gain inside the noise never pays for extra fields, extra branches, helpers or comments that the next reader must understand. If a small gain is kept anyway, write in the commit and in `plan.md` why the extra complexity is worth it, with the numbers.
   - Commit each kept change on its own, with the gain in the message.
   - Repeat until every row is WINS or LIMIT.
10. **Keep all documents up to date.** After EVERY change, kept or reverted, update before the next one:
    - `report.md`: add the new results as a new dated section. Keep the original results.
    - `analysis.md`: update the classifications and root causes.
    - `plan.md`: update Status and Actual gain. Re-sort by severity.
    - `limits.md`: add any case that now meets the step 7 rules.
    - `status.md`: update every cell, the "Loses to" column and the summary.
    The five files must never disagree with each other.

## Output

- `docs/benchmarks/report.md`: cleaned data.
- `docs/benchmarks/analysis.md`: findings, classifications, root causes.
- `docs/benchmarks/plan.md`: atomic improvements sorted by severity.
- `docs/benchmarks/limits.md`: cases with no further improvement possible, with proof and a plain "why". Create it only if there is at least one.
- `docs/benchmarks/status.md`: the matrix of scenarios against variations.

## Constraints

- If artifacts are missing or incomplete, say what is missing. Do not guess.
- Never run the benchmarks locally, and never on a self-hosted runner on the user's machine. This is final and has no exception: a local machine has other hardware, other load and another OS, so its numbers cannot be compared with the CI results and must not be used for any analysis or decision. Every number comes from a GitHub Actions run. Check correctness locally with `dotnet build` and `dotnet test` only. If a result is missing, run the workflow again (`gh workflow run`), do not run it on this machine.
- Never present a noisy single-run difference as a confirmed regression.
- Prefer the simpler code when the gain is not significant. Complexity that does not pay for itself is reverted, not kept "just in case".
- Never mark LIMIT or "no further improvement" without the step 7 evidence.
- Every LIMIT needs a clear "Why this cannot be improved" explanation. If you cannot explain it simply, you do not understand it well enough, so keep investigating.
- Never change the benchmarks to make Extreme look better. Fixes to benchmark mistakes go in `plan.md` first and are applied separately.
- Keep the library's purpose. Any optimization must keep: a value or an error (never both), no exceptions for expected failures, a clean public API for callers, and DTO use (serialization still works). If a speed gain breaks one of these, record it in `plan.md` as a trade-off and do not apply it without the user's approval.
