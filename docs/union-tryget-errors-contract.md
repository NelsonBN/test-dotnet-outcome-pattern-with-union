# TryGetValue(out ImmutableArray<Error>): what changed and where the variations still differ

Decision: approved by the user (plan item 2). Done in commit `ec172be` for `OutcomeUnionCustom` and `OutcomeUnionCustomExtreme`.

## The change in one sentence

When an outcome holds **no error** (a success, or a `default` outcome), `TryGetValue(out errors)` used to give back `default(ImmutableArray<Error>)`. It now gives back an **empty array**. The return value (`true` or `false`) did not change.

Why it matters: `default(ImmutableArray<T>)` is a "not created" array. Calling `.Length` or enumerating it throws `NullReferenceException`. An empty array is safe to use. The five classic variations (class, record class, struct, readonly struct, record struct) always gave back an empty array. Now the two custom unions do the same.

Why it is faster: the old code tested `_isError && _errors.IsDefault`. The new code tests only `_errors.IsDefault`. That is one test less on a path that is called in every `switch`.

## What each variation returns now

`TryGetValue(out errors)`, value result `Outcome<T>`. "empty" means a non-default empty array.

| State | Class, RecordClass, Struct, ReadonlyStruct, RecordStruct | UnionCustom, UnionCustomExtreme (before) | UnionCustom, UnionCustomExtreme (now) | Union (declared) |
|---|---|---|---|---|
| Success (has a value) | `false`, empty | `false`, **default** | `false`, empty | no `TryGetValue`; the pattern `is ImmutableArray<Error> e` does not match |
| Error with errors | `true`, the array | `true`, the array | `true`, the array | pattern matches, the array |
| Error created with a default array | `true`, empty | `true`, empty | `true`, empty | pattern matches, the boxed default array is read as empty by `Errors` |
| `default(Outcome<T>)` (struct only) | **`true`**, empty (a default struct counts as a failure) | `false`, **default** | **`false`**, empty (no value) | no value; the pattern does not match |

Void result `Outcome`:

| State | Classic variations | UnionCustom, UnionCustomExtreme (before) | UnionCustom, UnionCustomExtreme (now) |
|---|---|---|---|
| Success | `false`, empty | `false`, **default** | `false`, empty |
| Error | `true`, the array | `true`, the array | `true`, the array |
| `default(Outcome)` | **`true`**, empty (a default struct is a failure) | `false`, **default** (a default is a success) | `false`, empty (a default is a success) |

The classic classes cannot be `default` (a class reference is `null`), so the `default` rows only apply to the struct variations and the unions.

## What is still different (not changed, listed in `AGENTS.md` as intentional)

1. **`default` of a value outcome.** Classic structs treat `default` as a failure with empty errors, so `TryGetValue(out errors)` returns `true` and `HasValue` is always `true`. The custom unions treat `default` as "no value": `TryGetValue` returns `false` and `HasValue` is `false`.
2. **`default` of a void outcome.** Classic void structs: `default` is a failure. Unions: `default` is a success (`default(OutcomeUnion.Outcome).IsSuccess` is `true`).
3. **The declared union has no `TryGetValue` at all.** The language compiler uses `TryGetValue` and `HasValue` to match patterns when they exist, and a declared union that defines them recurses forever. It uses `is ImmutableArray<Error> errors` instead.

After this change the only remaining differences in this member are items 1 to 3. They come from how a union represents "no value", not from the empty array.

## What this means for callers

- Code that did `if(!outcome.TryGetValue(out var errors)) { use(errors.Length); }` on a union used to throw for a success. It does not throw any more.
- Code that tested `errors.IsDefault` to find out "this was not an error" must test the return value instead. The return value was always the right test.

## Tests

Six tests changed, three in each custom union project (they now assert an empty array instead of `IsDefault`): `Given_SuccessfulOutcome_When_TryGetValueErrors_*`, `Given_SuccessfulVoidOutcome_When_TryGetValueErrors_*`, `Given_DefaultOutcome_When_Read_*`. They were run first and failed (red), then the code was changed (green). The test names already said "ReturnsFalseWithEmptyErrors", so the new assertions match the names.

## Effect on the benchmark baseline

`OutcomeUnionCustom` is the benchmark baseline, so its numbers on this member move too. Compare runs before and after this change (commit `ec172be`) with care. The CI results show whether the change gives a real gain; if it does not, the old behavior can come back with the old tests.
