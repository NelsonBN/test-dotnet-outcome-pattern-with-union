# Two optimizations that break a project rule (plan items 13 and 14)

Status: **item 14 is decided: it stays out** (decision of the user, 2026-12-21, following the recommendation). **Item 13 is still waiting for a decision.** Neither is applied. This page explains what each one does, which rule of `AGENTS.md` it breaks, what it would gain, what it would cost, and how it would make `OutcomeUnionCustomExtreme` differ from the other variations.

Numbers below come from CI runs 50687840172 and 50687834782 (pinned settings). GitHub gave each class a different CPU, so only the comparison **inside one class of one run** is reliable. Times are Mean in ns per call; "B" is allocated bytes per call.

## Where the time goes today

Creating an outcome from errors has two costs: allocating a new array and copying the errors into it. Extreme (before plan item 18, which fixes an unrelated slowness in `From(Error[])`):

| Scenario | Time | Allocation |
|---|---:|---:|
| `From(Error)` (one error) | 5 to 8 ns | 32 B |
| `From(Error[])`, 5 errors | 16 to 33 ns | 64 B |
| `From(List<Error>)`, 5 errors | 12 to 18 ns | 64 B |
| `From(ReadOnlySpan<Error>)`, 5 errors | 16 to 18 ns | 64 B |
| Wrap an `ImmutableArray<Error>` that already exists (the constructor) | 0.02 to 0.3 ns | 0 B |

The last row is the floor: when no array has to be created, the whole operation costs almost nothing. Items 13 and 14 try to get closer to that floor.

## Item 13: wrap the caller's array without copying

### What it does

`From(Error[] errors)` and the implicit conversion from `Error[]` would call `ImmutableCollectionsMarshal.AsImmutableArray(errors)`. That gives an `ImmutableArray<Error>` that **uses the same array** the caller passed. No new array, no copy, no allocation.

### Which rule it breaks

`AGENTS.md`: "Every overload copies its input once." With item 13, the array overload would copy zero times.

### Why it would help

The creation from an array would cost about the same as wrapping an existing array (0.02 to 0.3 ns in the table) plus a null check, instead of 16 to 33 ns and 64 B. That is an estimate from the floor in the table, not a measurement of this change. A measurement needs an implementation and a CI run.

It helps only the `Error[]` overload (and the implicit conversion from `Error[]`). A `List<Error>` cannot be wrapped this way: its internal array can be longer than the list and can change later. A `ReadOnlySpan<Error>` is not an array at all. Those two still need a copy.

### What it costs (the real reason for the rule)

An `ImmutableArray` promises that nobody can change it. With a wrapped array that promise depends on the caller:

```csharp
Error[] errors = [new("a"), new("b")];
var outcome = Outcome<int>.From(errors);
errors[0] = new("changed");        // the outcome now reports "changed"
```

- The outcome changes after it was created. A result that was already passed to another layer, logged or compared would silently change.
- It is not thread safe: another thread can write while a reader reads.
- Today the caller cannot cause this. With the copy the outcome is protected from its caller.

How to reduce the risk: document that `From(Error[])` takes ownership of the array and the caller must not touch it again; or offer the zero-copy method under a different name (for example `FromOwned(Error[])`) so the safe `From` keeps copying. A different name also keeps the existing API unchanged.

### How it differs from the other variations

- It would be a **public behavior difference** (aliasing), not only an internal one. `AGENTS.md` allows Extreme to differ in internals but requires the same public API and semantics.
- The same optimization could be added to all eight variations (`AsImmutableArray` is available to all). That would keep them equal, but the classic variations would then also lose the copy protection, which is a design decision about the whole project.
- If only Extreme did it, a benchmark would compare "copy and protect" against "no copy", and the result would say more about the missing protection than about the union representation.

## Item 14: store a single error without an array

### What it does

Today `From(Error)` builds an array of one element (32 B). The idea: keep the single `Error` in a field of the struct and create the array only when somebody asks for the `ImmutableArray<Error>`.

### Which rule it breaks

`AGENTS.md`: "Same storage and semantics: `ImmutableArray<Error>` errors, ..." The struct would store a second thing (a single error) next to the array.

### Why it looks attractive

The 32 B allocation and about 5 to 8 ns would disappear from `From(Error)` and from the implicit conversion from `Error`. One error is the most common failure, so the case is common.

### Why I do not recommend it

- **The allocation does not disappear, it moves.** `Errors` and `TryGetValue(out errors)` must return an `ImmutableArray<Error>`. For a single stored error they would have to create the array at that moment. A struct is read-only and cannot cache it. So every read of `Errors` would allocate 32 B and cost the same 5 to 8 ns. If the errors are read once, the total is the same or worse; if they are read twice, it is worse.
- The struct gets bigger: one more `Error` (8 B, a string reference) and a flag. Every outcome, including every success, becomes larger and is copied more.
- Every read gets one more branch (single error or array?), and the reads are the part that Extreme just improved (plan item 3).
- It changes what "the errors" are: two storage forms instead of one.

Result: a gain only for code that creates many failures and rarely reads the errors. For a normal layered application (the stated use of the library) that is not the common pattern.

## Summary

| | Item 13 (wrap the array) | Item 14 (store one error inline) |
|---|---|---|
| Rule broken | "copies its input once" | "same storage: `ImmutableArray<Error>`" |
| Expected gain | large on `From(Error[])` only (estimate from the 0.02 to 0.3 ns floor) | none in total: the allocation moves to the read |
| Main cost | the caller can change the outcome after creation; not thread safe | bigger struct, one more branch on every read, two storage forms |
| Public behavior differs from the others | yes (aliasing) | no, but the layout differs |
| My recommendation | optional: only as a separate named method (`FromOwned`) or for all variations together | do not do |

What I need from you:
1. Item 13: no, or yes as a separately named method, or yes for all variations.
2. Item 14: confirm it stays out.

If you answer yes to item 13, the next steps are: write the tests first (the aliasing behavior and the ownership contract), implement it, measure it in CI, and keep it only if the gain is clear.
