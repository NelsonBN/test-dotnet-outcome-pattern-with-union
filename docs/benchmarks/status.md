# Status: Extreme against every other variation

Source: CI run 50790630927 (PR #6, commit 8098263: plan items 2 and 18 on top of item 3). Earlier states: reference run 50658489242 gives 210 WINS / 98 CONTINUE, run 50687840172 (item 3) gives 231 / 77.

Each cell shows the delta of Extreme against that variation: Mean in % and Allocated in B (positive = Extreme is slower or allocates more). `UnionCustom` is the baseline. Every cell compares inside one class of one run, so it is valid even though GitHub gives each job a different CPU. Most remaining CONTINUE cells are NEEDS RERUN rows under 1 ns, where one run proves nothing.

Checked under the default runtime settings too (tiering and PGO on, plan item 17): Extreme's lead on `Switching*` and `TryGetting*` stays (0.0x to 0.6x of Struct).

| Scenario | Extreme (ns / B) | RecordStruct | Struct | ReadonlyStruct | Class | RecordClass | Union | UnionCustom | Loses to |
|---|---|---|---|---|---|---|---|---|---|
| CheckingHasValueValueOutcome (Success=False) | 0.0005 / 0 | WINS (-97%, +0 B) | WINS (-73%, +0 B) | WINS (-73%, +0 B) | WINS (+0%, +0 B) | WINS (-15%, +0 B) | WINS (-94%, +0 B) | WINS (+311%, +0 B) | none |
| CheckingHasValueValueOutcome (Success=True) | 0.0006 / 0 | WINS (+0%, +0 B) | WINS (-32%, +0 B) | WINS (-74%, +0 B) | WINS (-70%, +0 B) | WINS (+0%, +0 B) | WINS (+407%, +0 B) | WINS (-95%, +0 B) | none |
| CheckingHasValueVoidOutcome (Success=False) | 0.0163 / 0 | CONTINUE NEEDS RERUN (+428%, +0 B) | WINS (-6%, +0 B) | CONTINUE NEEDS RERUN (+6787%, +0 B) | WINS (-40%, +0 B) | WINS (+12%, +0 B) | WINS (-20%, +0 B) | WINS (+40%, +0 B) | ReadonlyStruct +6787%, RecordStruct +428% |
| CheckingHasValueVoidOutcome (Success=True) | 0.0355 / 0 | WINS (+68%, +0 B) | CONTINUE NEEDS RERUN (+329%, +0 B) | WINS (+59%, +0 B) | WINS (+59%, +0 B) | WINS (+85%, +0 B) | WINS (+153%, +0 B) | WINS (+73%, +0 B) | Struct +329% |
| CheckingIsSuccessValueOutcome (Success=False) | 0.0199 / 0 | WINS (+0%, +0 B) | WINS (-10%, +0 B) | WINS (-6%, +0 B) | WINS (-2%, +0 B) | WINS (-5%, +0 B) | WINS (-99%, +0 B) | WINS (-2%, +0 B) | none |
| CheckingIsSuccessValueOutcome (Success=True) | 0.0202 / 0 | WINS (+10%, +0 B) | WINS (-7%, +0 B) | WINS (-6%, +0 B) | WINS (-5%, +0 B) | WINS (-5%, +0 B) | WINS (-98%, +0 B) | WINS (-4%, +0 B) | none |
| CheckingIsSuccessVoidOutcome (Success=False) | 0.0047 / 0 | WINS (-78%, +0 B) | WINS (-60%, +0 B) | WINS (-67%, +0 B) | WINS (-20%, +0 B) | WINS (+542%, +0 B) | WINS (+0%, +0 B) | WINS (-70%, +0 B) | none |
| CheckingIsSuccessVoidOutcome (Success=True) | 0.0000 / 0 | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (+0%, +0 B) | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (-100%, +0 B) | none |
| CreatingErrorValueOutcome | 7.95 / 32 | WINS (-3%, +0 B) | WINS (-2%, +0 B) | WINS (+1%, +0 B) | WINS (-44%, -40 B) | WINS (-45%, -40 B) | WINS (-35%, -24 B) | WINS (+1%, +0 B) | none |
| CreatingErrorVoidOutcome | 4.26 / 32 | WINS (+2%, +0 B) | WINS (+2%, +0 B) | WINS (+2%, +0 B) | WINS (-54%, -32 B) | WINS (-55%, -32 B) | WINS (-50%, -24 B) | CONTINUE NEEDS RERUN (+5%, +0 B) | UnionCustom +5% |
| CreatingErrorsFromArrayValueOutcome | 12.73 / 64 | WINS (+2%, +0 B) | WINS (-1%, +0 B) | WINS (-1%, +0 B) | WINS (-28%, -40 B) | WINS (-30%, -40 B) | WINS (-21%, -24 B) | WINS (+1%, +0 B) | none |
| CreatingErrorsFromArrayVoidOutcome | 15.02 / 64 | CONTINUE CONFIRMED (+6%, +0 B) | CONTINUE CONFIRMED (+6%, +0 B) | CONTINUE CONFIRMED (+5%, +0 B) | WINS (-34%, -32 B) | WINS (-35%, -32 B) | WINS (-30%, -24 B) | CONTINUE CONFIRMED (+3%, +0 B) | Struct +6%, RecordStruct +6%, ReadonlyStruct +5%, UnionCustom +3% |
| CreatingErrorsFromHashSetValueOutcome | 88.92 / 104 | CONTINUE CONFIRMED (+4%, +0 B) | WINS (-3%, +0 B) | CONTINUE CONFIRMED (+4%, +0 B) | WINS (-6%, -40 B) | WINS (-7%, -40 B) | WINS (-2%, -24 B) | WINS (+1%, +0 B) | RecordStruct +4%, ReadonlyStruct +4% |
| CreatingErrorsFromHashSetVoidOutcome | 76.06 / 104 | WINS (+3%, +0 B) | WINS (-5%, +0 B) | CONTINUE CONFIRMED (+5%, +0 B) | WINS (-1%, -32 B) | WINS (-4%, -32 B) | WINS (-7%, -24 B) | WINS (-4%, +0 B) | ReadonlyStruct +5% |
| CreatingErrorsFromImmutableArrayValueOutcome | 0.0000 / 0 | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (-100%, -40 B) | WINS (-100%, -40 B) | WINS (-100%, -24 B) | WINS (-100%, +0 B) | none |
| CreatingErrorsFromImmutableArrayVoidOutcome | 0.0011 / 0 | WINS (+426%, +0 B) | WINS (+14%, +0 B) | WINS (-87%, +0 B) | WINS (-100%, -32 B) | WINS (-100%, -32 B) | WINS (-100%, -24 B) | WINS (-92%, +0 B) | none |
| CreatingErrorsFromLazyValueOutcome | 61.34 / 64 | WINS (-21%, +0 B) | WINS (-19%, +0 B) | WINS (-23%, +0 B) | WINS (-26%, -40 B) | WINS (-24%, -40 B) | WINS (-22%, -24 B) | WINS (-14%, +0 B) | none |
| CreatingErrorsFromLazyVoidOutcome | 64.52 / 64 | WINS (-21%, +0 B) | WINS (-17%, +0 B) | WINS (-19%, +0 B) | WINS (-26%, -32 B) | WINS (-25%, -32 B) | WINS (-23%, -24 B) | WINS (-20%, +0 B) | none |
| CreatingErrorsFromListValueOutcome | 8.44 / 64 | WINS (-6%, +0 B) | WINS (-5%, +0 B) | WINS (-8%, +0 B) | WINS (-36%, -40 B) | WINS (-35%, -40 B) | WINS (-29%, -24 B) | WINS (-8%, +0 B) | none |
| CreatingErrorsFromListVoidOutcome | 7.66 / 64 | WINS (-8%, +0 B) | WINS (-4%, +0 B) | WINS (-6%, +0 B) | WINS (-42%, -32 B) | WINS (-43%, -32 B) | WINS (-35%, -24 B) | WINS (-5%, +0 B) | none |
| CreatingSuccessVoidOutcome | 0.3749 / 0 | WINS (+0%, +0 B) | CONTINUE NEEDS RERUN (+2712%, +0 B) | CONTINUE NEEDS RERUN (+591%, +0 B) | WINS (-92%, -32 B) | WINS (-93%, -32 B) | CONTINUE NEEDS RERUN (+1180%, +0 B) | CONTINUE NEEDS RERUN (+2237%, +0 B) | Struct +2712%, UnionCustom +2237%, Union +1180%, ReadonlyStruct +591% |
| CreatingValueOutcome | 0.3467 / 0 | CONTINUE NEEDS RERUN (+22427%, +0 B) | WINS (+1%, +0 B) | CONTINUE NEEDS RERUN (+466%, +0 B) | WINS (-96%, -40 B) | WINS (-96%, -40 B) | CONTINUE NEEDS RERUN (+7668%, +0 B) | WINS (-0%, +0 B) | RecordStruct +22427%, Union +7668%, ReadonlyStruct +466% |
| GettingErrorsValueOutcome (ErrorsCount=1) | 0.3351 / 0 | WINS (-1%, +0 B) | WINS (-39%, +0 B) | CONTINUE NEEDS RERUN (+9%, +0 B) | WINS (-35%, +0 B) | WINS (-18%, +0 B) | WINS (-70%, +0 B) | CONTINUE NEEDS RERUN (+5%, +0 B) | ReadonlyStruct +9%, UnionCustom +5% |
| GettingErrorsValueOutcome (ErrorsCount=5) | 0.3132 / 0 | WINS (-13%, +0 B) | WINS (-43%, +0 B) | WINS (-10%, +0 B) | WINS (-34%, +0 B) | WINS (-29%, +0 B) | WINS (-72%, +0 B) | WINS (-15%, +0 B) | none |
| GettingErrorsVoidOutcome (ErrorsCount=1) | 0.2195 / 0 | WINS (+5%, +0 B) | WINS (-6%, +0 B) | WINS (+1%, +0 B) | WINS (-54%, +0 B) | WINS (-54%, +0 B) | WINS (-4%, +0 B) | WINS (-19%, +0 B) | none |
| GettingErrorsVoidOutcome (ErrorsCount=5) | 0.2266 / 0 | CONTINUE NEEDS RERUN (+10%, +0 B) | WINS (+5%, +0 B) | WINS (-13%, +0 B) | WINS (-52%, +0 B) | WINS (-49%, +0 B) | WINS (+2%, +0 B) | WINS (+0%, +0 B) | RecordStruct +10% |
| GettingValueOutcome | 0.4824 / 0 | WINS (+9%, +0 B) | LIMIT (+13%, +0 B) | WINS (+3%, +0 B) | WINS (-32%, +0 B) | WINS (-33%, +0 B) | WINS (-73%, +0 B) | LIMIT (+7%, +0 B) | Struct +13%, UnionCustom +7% |
| ImplicitFromArrayValueOutcome | 19.80 / 64 | WINS (+1%, +0 B) | WINS (+1%, +0 B) | WINS (-2%, +0 B) | WINS (-32%, -40 B) | WINS (-34%, -40 B) | WINS (-24%, -24 B) | WINS (-1%, +0 B) | none |
| ImplicitFromArrayVoidOutcome | 8.22 / 64 | WINS (-6%, +0 B) | WINS (-2%, +0 B) | WINS (-4%, +0 B) | WINS (-42%, -32 B) | WINS (-42%, -32 B) | WINS (-34%, -24 B) | WINS (-2%, +0 B) | none |
| ImplicitFromErrorValueOutcome | 7.04 / 32 | WINS (-0%, +0 B) | WINS (-5%, +0 B) | WINS (-1%, +0 B) | WINS (-45%, -40 B) | WINS (-45%, -40 B) | WINS (-35%, -24 B) | WINS (+2%, +0 B) | none |
| ImplicitFromErrorVoidOutcome | 6.65 / 32 | CONTINUE CONFIRMED (+7%, +0 B) | WINS (+1%, +0 B) | CONTINUE NEEDS RERUN (+4%, +0 B) | WINS (-58%, -32 B) | WINS (-62%, -32 B) | WINS (-52%, -24 B) | CONTINUE CONFIRMED (+9%, +0 B) | UnionCustom +9%, RecordStruct +7%, ReadonlyStruct +4% |
| ImplicitFromListValueOutcome | 8.62 / 64 | WINS (-11%, +0 B) | WINS (-11%, +0 B) | WINS (-14%, +0 B) | WINS (-37%, -40 B) | WINS (-35%, -40 B) | WINS (-35%, -24 B) | WINS (-9%, +0 B) | none |
| ImplicitFromListVoidOutcome | 13.70 / 64 | WINS (-6%, +0 B) | WINS (-3%, +0 B) | WINS (-8%, +0 B) | WINS (-39%, -32 B) | WINS (-39%, -32 B) | WINS (-37%, -24 B) | WINS (-5%, +0 B) | none |
| ImplicitFromSpanValueOutcome | 15.90 / 64 | WINS (+1%, +0 B) | WINS (+2%, +0 B) | WINS (-3%, +0 B) | WINS (-27%, -40 B) | WINS (-30%, -40 B) | WINS (-23%, -24 B) | WINS (-0%, +0 B) | none |
| ImplicitFromSpanVoidOutcome | 17.71 / 64 | WINS (+2%, +0 B) | WINS (+2%, +0 B) | WINS (+2%, +0 B) | WINS (-34%, -32 B) | WINS (-35%, -32 B) | WINS (-30%, -24 B) | WINS (-0%, +0 B) | none |
| SwitchingValueOutcome (Success=False) | 1.62 / 0 | WINS (-57%, +0 B) | WINS (-57%, +0 B) | WINS (-58%, +0 B) | WINS (-57%, +0 B) | WINS (-57%, +0 B) | WINS (-36%, +0 B) | WINS (-69%, +0 B) | none |
| SwitchingValueOutcome (Success=True) | 0.6620 / 0 | CONTINUE NEEDS RERUN (+105%, +0 B) | CONTINUE NEEDS RERUN (+115%, +0 B) | CONTINUE NEEDS RERUN (+109%, +0 B) | CONTINUE NEEDS RERUN (+98%, +0 B) | WINS (-30%, +0 B) | WINS (-58%, +0 B) | CONTINUE NEEDS RERUN (+6%, +0 B) | Struct +115%, ReadonlyStruct +109%, RecordStruct +105%, Class +98%, UnionCustom +6% |
| SwitchingVoidOutcome (Success=False) | 0.5646 / 0 | WINS (-81%, +0 B) | WINS (-77%, +0 B) | WINS (-77%, +0 B) | WINS (-77%, +0 B) | WINS (-81%, +0 B) | CONTINUE NEEDS RERUN (+10%, +0 B) | WINS (-82%, +0 B) | Union +10% |
| SwitchingVoidOutcome (Success=True) | 0.5840 / 0 | WINS (-79%, +0 B) | WINS (-76%, +0 B) | WINS (-76%, +0 B) | WINS (-79%, +0 B) | WINS (-79%, +0 B) | CONTINUE NEEDS RERUN (+123%, +0 B) | WINS (-79%, +0 B) | Union +123% |
| TryGettingErrorsValueOutcome (ErrorsCount=1) | 0.3163 / 0 | WINS (-90%, +0 B) | WINS (-92%, +0 B) | WINS (-90%, +0 B) | WINS (-91%, +0 B) | WINS (-91%, +0 B) | CONTINUE NEEDS RERUN (+1870%, +0 B) | WINS (-90%, +0 B) | Union +1870% |
| TryGettingErrorsValueOutcome (ErrorsCount=5) | 0.3137 / 0 | WINS (-90%, +0 B) | WINS (-91%, +0 B) | WINS (-90%, +0 B) | WINS (-91%, +0 B) | WINS (-91%, +0 B) | CONTINUE NEEDS RERUN (+2479%, +0 B) | WINS (-91%, +0 B) | Union +2479% |
| TryGettingErrorsVoidOutcome (ErrorsCount=1) | 0.2408 / 0 | WINS (-89%, +0 B) | WINS (-89%, +0 B) | WINS (-90%, +0 B) | WINS (-90%, +0 B) | WINS (-89%, +0 B) | CONTINUE NEEDS RERUN (+1839%, +0 B) | WINS (-89%, +0 B) | Union +1839% |
| TryGettingErrorsVoidOutcome (ErrorsCount=5) | 0.2077 / 0 | WINS (-90%, +0 B) | WINS (-91%, +0 B) | WINS (-91%, +0 B) | WINS (-91%, +0 B) | WINS (-90%, +0 B) | CONTINUE NEEDS RERUN (+1405%, +0 B) | WINS (-90%, +0 B) | Union +1405% |
| TryGettingValueOutcome | 0.4995 / 0 | WINS (+1%, +0 B) | CONTINUE NEEDS RERUN (+23%, +0 B) | WINS (+6%, +0 B) | WINS (+5%, +0 B) | WINS (-2%, +0 B) | WINS (-64%, +0 B) | WINS (+7%, +0 B) | Struct +23% |

WINS: 270, CONTINUE: 36, LIMIT: 2

LIMIT cells: the `GettingValue` row (same instructions as Struct, see `limits.md` item 1).

Rows still CONTINUE, worst first:

- CreatingValueOutcome vs RecordStruct: +22427% (NEEDS RERUN)
- CreatingValueOutcome vs Union: +7668% (NEEDS RERUN)
- CheckingHasValueVoidOutcome Success=False vs ReadonlyStruct: +6787% (NEEDS RERUN)
- CreatingSuccessVoidOutcome vs Struct: +2712% (NEEDS RERUN)
- TryGettingErrorsValueOutcome ErrorsCount=5 vs Union: +2479% (NEEDS RERUN)
- CreatingSuccessVoidOutcome vs UnionCustom: +2237% (NEEDS RERUN)
- TryGettingErrorsValueOutcome ErrorsCount=1 vs Union: +1870% (NEEDS RERUN)
- TryGettingErrorsVoidOutcome ErrorsCount=1 vs Union: +1839% (NEEDS RERUN)
- TryGettingErrorsVoidOutcome ErrorsCount=5 vs Union: +1405% (NEEDS RERUN)
- CreatingSuccessVoidOutcome vs Union: +1180% (NEEDS RERUN)
- CreatingSuccessVoidOutcome vs ReadonlyStruct: +591% (NEEDS RERUN)
- CreatingValueOutcome vs ReadonlyStruct: +466% (NEEDS RERUN)
- CheckingHasValueVoidOutcome Success=False vs RecordStruct: +428% (NEEDS RERUN)
- CheckingHasValueVoidOutcome Success=True vs Struct: +329% (NEEDS RERUN)
- SwitchingVoidOutcome Success=True vs Union: +123% (NEEDS RERUN)
- SwitchingValueOutcome Success=True vs Struct: +115% (NEEDS RERUN)
- SwitchingValueOutcome Success=True vs ReadonlyStruct: +109% (NEEDS RERUN)
- SwitchingValueOutcome Success=True vs RecordStruct: +105% (NEEDS RERUN)
- SwitchingValueOutcome Success=True vs Class: +98% (NEEDS RERUN)
- TryGettingValueOutcome vs Struct: +23% (NEEDS RERUN)
- GettingValueOutcome vs Struct: +13% (NEEDS RERUN)
- GettingErrorsVoidOutcome ErrorsCount=5 vs RecordStruct: +10% (NEEDS RERUN)
- SwitchingVoidOutcome Success=False vs Union: +10% (NEEDS RERUN)
- GettingErrorsValueOutcome ErrorsCount=1 vs ReadonlyStruct: +9% (NEEDS RERUN)
- ImplicitFromErrorVoidOutcome vs UnionCustom: +9% (CONFIRMED)
