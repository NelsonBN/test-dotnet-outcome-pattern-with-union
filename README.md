# test-dotnet-outcome-pattern-with-union

An experiment, not a library: the **Outcome pattern** implemented the classic way versus built on the **C# 15 `union`** type (.NET 11), measured with [BenchmarkDotNet](https://benchmarkdotnet.org/) for speed and allocations.

The question: *does a C# 15 `union` make a better Outcome type than the existing approaches, in performance, allocations and ergonomics?*

## Fair comparison

The non-union variants (struct, readonly struct, record struct, class, record class) follow one nearly identical implementation: the same members, constructor overloads, storage (`ImmutableArray<Error>`), exceptions and benchmark inputs. The **union is the only variant allowed to differ** (the language does not let it declare fields, `Value` or constructors), while the hand-written non-boxing `OutcomeUnionCustom` project is the **baseline** of every benchmark, so `Ratio` reads "variant vs custom union". The unavoidable differences are listed in `AGENTS.md` under *Intentional deviations*.

## Variants

Each variant is its own project `src/Outcome<Variant>/` (namespace `Outcome<Variant>`) with the same type names in every project, both in one file in the project root, `Outcome.cs`: `Outcome<TValue>` (value) and `Outcome` (void). Each project also carries its own copy of `Error` and `ErrorCollection` (no shared project), so `OutcomeStruct.Error` and `OutcomeClass.Error` are different types.

| Variant | Types |
|---------|-------|
| struct, readonly struct, record struct | `OutcomeStruct`, `OutcomeReadonlyStruct`, `OutcomeRecordStruct` |
| sealed class, sealed record class | `OutcomeClass`, `OutcomeRecordClass` |
| C# 15 union | `union Outcome<T>(T, ImmutableArray<Error>)` / `union Outcome(ImmutableArray<Error>)` |
| C# 15 union, non-boxing | hand-written `[Union]` readonly struct `Outcome<T>` / `Outcome` in `OutcomeUnionCustom` with real fields, `HasValue` and `TryGetValue` (benchmarked as `UnionCustom_*`) |
| C# 15 union, non-boxing, extreme | copy of `OutcomeUnionCustom` in `OutcomeUnionCustomExtreme`, the playground for aggressive performance experiments (benchmarked as `UnionCustomExtreme_*`, not a baseline) |

The declared `union` boxes its `ImmutableArray<Error>` case into one `object?` field: with 5 errors it allocates 88 B versus 64 B for the structs (24 B box). A single `Error` is created with `From(error)`. The non-boxing variant exists to measure how much of that gap the boxing explains.

Failed results accept a single `Error` or a collection of errors: `Error[]`, `List<Error>`, `ImmutableArray<Error>`, `ReadOnlySpan<Error>` and any `IEnumerable<Error>` (sets, queues, lazy sequences; dictionaries are not supported). The errors are copied once into an immutable array. Every variant (including both unions) offers the same API: constructors only for the success value and an `ImmutableArray<Error>`, and `From(...)` factories for everything else. Each factory except `IEnumerable<Error>` (C# forbids conversions from an interface) also has an `implicit operator` twin that calls it, so `OutcomeX r = error;` works on every variant.

**Union limitation:** `OutcomeUnion.Outcome<T>` cannot represent a `T` that overlaps `ImmutableArray<Error>` (such as `object`), nor a `null` success value; the non-union value results accept both. The comparison covers non-null, non-overlapping payloads.

## Benchmarks

Benchmarks live in the single project `tests/Outcome.Benchmarks/` (it references every variant project and builds one `Error` input per variant), one folder per scenario with the value and void classes side by side:

| Scenario | Classes |
|----------|---------|
| create success (value / void) | `Creating/CreatingValueOutcomeBenchmarks`, `Creating/CreatingSuccessVoidOutcomeBenchmarks` |
| create error (value / void) | `Creating/CreatingErrorValueOutcomeBenchmarks`, `Creating/CreatingErrorVoidOutcomeBenchmarks` |
| errors from each collection type (array, `List`, `ImmutableArray`, `HashSet`, lazy `IEnumerable`) | `Collections/CreatingErrorsFrom<Collection>ValueOutcomeBenchmarks` and `...VoidOutcomeBenchmarks` |
| implicit conversion from Error, Error[], List<Error>, ReadOnlySpan<Error> (value / void) | `Implicit/ImplicitFrom<Source>ValueOutcomeBenchmarks` and `...VoidOutcomeBenchmarks` |
| non-throwing read with `TryGetValue` (value, errors with 1 and 5; value / void) | `Reading/TryGetting{Value,ErrorsValue,ErrorsVoid}OutcomeBenchmarks` (the union uses `is` patterns) |
| `HasValue` on success and failure (value / void; the union uses `is not null`) | `Checking/CheckingHasValue{Value,Void}OutcomeBenchmarks` |
| branch on `if(result.IsSuccess)`, read `Errors` (1 or 5 errors) and `Value`/`GetValue()` | `Checking/CheckingIsSuccess...`, `Reading/GettingErrors...` (value and void) and `Reading/GettingValueOutcomeBenchmarks` |
| consume by case (value / void; the unions use a `switch` expression, the others a `TryGetValue` chain) | `Switching/Switching{Value,Void}OutcomeBenchmarks` |
| consume by case over mixed successes and errors (value / void; 50 %, 90 % and 99 % successes, same seeded sequence for every variant) | `Switching/SwitchingMixed{Value,Void}OutcomeBenchmarks` |

Closed hierarchies, tuples and exceptions are out of scope.

## Unit tests

Each variant has its own test project, `tests/<Variant>.Tests/` (xunit v3, AwesomeAssertions, coverlet.MTP), with the same three files: `OutcomeTests.cs`, `ErrorTests.cs`, `ErrorCollectionTests.cs`. The five non-union suites are near-identical (record variants add equality and `ToString` tests; the struct variants add `default` tests); the two union suites differ only where the API does (`GetValue()`, no constructors, no `HasValue`/`TryGetValue` on the declared union).

```bash
dotnet test --solution test-dotnet-outcome-pattern-with-union.slnx
dotnet run .claude/skills/dotnet-tests/scripts/tests.cs -- coverage
dotnet run .claude/skills/dotnet-tests/scripts/tests.cs -- mutation
```

The tests are characterization tests of existing behaviour; Stryker.NET mutation runs prove they can fail (100% mutation score, no survivors, for the five non-union variants and `OutcomeUnionCustom`; `mutation-tests.bat -o` or `.sh -o` also opens the HTML reports). Line and branch coverage is 100% for every source file. Stryker.NET 5.1.0 (the newest release) cannot mutate `OutcomeUnion`: its bundled Roslyn does not parse the `union` declaration (it reads the members as top-level statements, the mutated copy fails to compile and Stryker crashes in its rollback code with `ArgumentOutOfRangeException`). That project is therefore ignored for mutation testing for now (`mutationIgnore` in `.config/dotnet-tests.json`, skipped in `mutation-tests.bat`/`.sh`); it is covered by the 100% line and branch gate only. Revisit when Stryker supports C# 15 unions.

## Running the benchmarks

```bash
dotnet build
dotnet run -c Release --project tests/Outcome.Benchmarks -- --filter "*CreatingValueOutcome*" --job short --inProcess
```

BenchmarkDotNet 0.15.8 does not recognise the net11 runtime, so `--inProcess` is currently required (the GitHub Actions workflow uses it too). See `AGENTS.md` for the full conventions.

## Results

No published results yet. Add them here, from a single machine and run, once the full benchmarks have been executed.
