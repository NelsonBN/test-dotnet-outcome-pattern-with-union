# Status: Extreme against every other variation

Source: CI run 50831761245 (PR #6, commit 0ec8e2b: items 2, 3 and 18 kept, plus the new mixed switching classes). Earlier states: reference run 50658489242 gives 210 WINS / 98 CONTINUE, run 50687840172 (item 3) 231 / 77, run 50790630927 (items 2 and 18) 270 / 36 / 2.

Each cell shows the delta of Extreme against that variation: Mean in % and Allocated in B (positive = Extreme is slower or allocates more). `UnionCustom` is the baseline. Every cell compares inside one class of one run, so it is valid even though GitHub gives each job a different CPU. Most remaining CONTINUE cells are NEEDS RERUN rows under 1 ns, where one run proves nothing.

Checked under the default runtime settings too (tiering and PGO on, plan item 17): Extreme's lead on `Switching*` and `TryGetting*` stays (0.0x to 0.6x of Struct).

| Scenario | Extreme (ns / B) | RecordStruct | Struct | ReadonlyStruct | Class | RecordClass | Union | UnionCustom | Loses to |
|---|---|---|---|---|---|---|---|---|---|
| CheckingHasValueValueOutcome (Success=False) | 0.2898 / 0 | CONTINUE NEEDS RERUN (+16479%, +0 B) | CONTINUE NEEDS RERUN (+800%, +0 B) | CONTINUE NEEDS RERUN (+788%, +0 B) | CONTINUE NEEDS RERUN (+603%, +0 B) | CONTINUE NEEDS RERUN (+1156%, +0 B) | CONTINUE NEEDS RERUN (+996%, +0 B) | WINS (+3%, +0 B) | RecordStruct +16479%, RecordClass +1156%, Union +996%, Struct +800%, ReadonlyStruct +788%, Class +603% |
| CheckingHasValueValueOutcome (Success=True) | 0.0098 / 0 | WINS (-27%, +0 B) | WINS (-32%, +0 B) | WINS (-59%, +0 B) | WINS (-32%, +0 B) | WINS (-79%, +0 B) | WINS (-56%, +0 B) | WINS (-47%, +0 B) | none |
| CheckingHasValueVoidOutcome (Success=False) | 0.0257 / 0 | WINS (+0%, +0 B) | WINS (+9%, +0 B) | CONTINUE NEEDS RERUN (+25%, +0 B) | WINS (-19%, +0 B) | CONTINUE NEEDS RERUN (+50%, +0 B) | WINS (+11%, +0 B) | CONTINUE NEEDS RERUN (+38%, +0 B) | RecordClass +50%, UnionCustom +38%, ReadonlyStruct +25% |
| CheckingHasValueVoidOutcome (Success=True) | 0.0231 / 0 | WINS (+15%, +0 B) | CONTINUE NEEDS RERUN (+58%, +0 B) | WINS (-11%, +0 B) | WINS (+11%, +0 B) | WINS (+22%, +0 B) | WINS (+3%, +0 B) | WINS (+26%, +0 B) | Struct +58% |
| CheckingIsSuccessValueOutcome (Success=False) | 0.0179 / 0 | CONTINUE NEEDS RERUN (+403%, +0 B) | WINS (+5%, +0 B) | WINS (-3%, +0 B) | WINS (-11%, +0 B) | WINS (+2%, +0 B) | WINS (-99%, +0 B) | WINS (-11%, +0 B) | RecordStruct +403% |
| CheckingIsSuccessValueOutcome (Success=True) | 0.0022 / 0 | WINS (-86%, +0 B) | WINS (+61%, +0 B) | WINS (+0%, +0 B) | WINS (-40%, +0 B) | WINS (+45%, +0 B) | WINS (-100%, +0 B) | WINS (+0%, +0 B) | none |
| CheckingIsSuccessVoidOutcome (Success=False) | 0.0085 / 0 | WINS (+54%, +0 B) | WINS (+4351%, +0 B) | WINS (+55%, +0 B) | WINS (+703%, +0 B) | WINS (-62%, +0 B) | WINS (+13%, +0 B) | WINS (+0%, +0 B) | none |
| CheckingIsSuccessVoidOutcome (Success=True) | 0.0016 / 0 | WINS (+68%, +0 B) | WINS (+0%, +0 B) | WINS (-80%, +0 B) | WINS (-79%, +0 B) | WINS (+0%, +0 B) | WINS (-66%, +0 B) | WINS (-83%, +0 B) | none |
| CreatingErrorValueOutcome | 7.94 / 32 | WINS (+0%, +0 B) | WINS (-1%, +0 B) | WINS (-1%, +0 B) | WINS (-43%, -40 B) | WINS (-44%, -40 B) | WINS (-34%, -24 B) | WINS (-2%, +0 B) | none |
| CreatingErrorVoidOutcome | 3.59 / 32 | WINS (+2%, +0 B) | WINS (-1%, +0 B) | WINS (-2%, +0 B) | WINS (-58%, -32 B) | WINS (-59%, -32 B) | WINS (-53%, -24 B) | WINS (+1%, +0 B) | none |
| CreatingErrorsFromArrayValueOutcome | 8.67 / 64 | WINS (-7%, +0 B) | WINS (+0%, +0 B) | WINS (-1%, +0 B) | WINS (-33%, -40 B) | WINS (-33%, -40 B) | WINS (-25%, -24 B) | WINS (-2%, +0 B) | none |
| CreatingErrorsFromArrayVoidOutcome | 16.73 / 64 | WINS (+6%, +0 B) | CONTINUE NEEDS RERUN (+8%, +0 B) | CONTINUE NEEDS RERUN (+9%, +0 B) | WINS (-29%, -32 B) | WINS (-30%, -32 B) | WINS (-25%, -24 B) | WINS (+4%, +0 B) | ReadonlyStruct +9%, Struct +8% |
| CreatingErrorsFromHashSetValueOutcome | 102.22 / 104 | WINS (-1%, +0 B) | WINS (-4%, +0 B) | WINS (-2%, +0 B) | WINS (-8%, -40 B) | WINS (-8%, -40 B) | WINS (-5%, -24 B) | WINS (-1%, +0 B) | none |
| CreatingErrorsFromHashSetVoidOutcome | 85.88 / 104 | WINS (+1%, +0 B) | WINS (+1%, +0 B) | WINS (+1%, +0 B) | WINS (-13%, -32 B) | WINS (-11%, -32 B) | WINS (-10%, -24 B) | WINS (+2%, +0 B) | none |
| CreatingErrorsFromImmutableArrayValueOutcome | 0.0009 / 0 | WINS (-97%, +0 B) | WINS (+71%, +0 B) | WINS (-95%, +0 B) | WINS (-100%, -40 B) | WINS (-100%, -40 B) | WINS (-100%, -24 B) | WINS (-88%, +0 B) | none |
| CreatingErrorsFromImmutableArrayVoidOutcome | 0.0039 / 0 | WINS (+309%, +0 B) | WINS (-43%, +0 B) | WINS (-36%, +0 B) | WINS (-100%, -32 B) | WINS (-100%, -32 B) | WINS (-100%, -24 B) | WINS (+125%, +0 B) | none |
| CreatingErrorsFromLazyValueOutcome | 59.53 / 64 | WINS (-24%, +0 B) | WINS (-21%, +0 B) | WINS (-25%, +0 B) | WINS (-29%, -40 B) | WINS (-37%, -40 B) | WINS (-27%, -24 B) | WINS (-22%, +0 B) | none |
| CreatingErrorsFromLazyVoidOutcome | 33.16 / 64 | WINS (-20%, +0 B) | WINS (-20%, +0 B) | WINS (-17%, +0 B) | WINS (-33%, -32 B) | WINS (-33%, -32 B) | WINS (-33%, -24 B) | WINS (-17%, +0 B) | none |
| CreatingErrorsFromListValueOutcome | 18.89 / 64 | WINS (-5%, +0 B) | WINS (-8%, +0 B) | WINS (-5%, +0 B) | WINS (-36%, -40 B) | WINS (-37%, -40 B) | WINS (-29%, -24 B) | WINS (-5%, +0 B) | none |
| CreatingErrorsFromListVoidOutcome | 15.27 / 64 | CONTINUE CONFIRMED (+6%, +0 B) | CONTINUE CONFIRMED (+8%, +0 B) | WINS (+2%, +0 B) | WINS (-31%, -32 B) | WINS (-31%, -32 B) | WINS (-30%, -24 B) | WINS (-4%, +0 B) | Struct +8%, RecordStruct +6% |
| CreatingSuccessVoidOutcome | 0.2778 / 0 | WINS (+0%, +0 B) | CONTINUE NEEDS RERUN (+15008%, +0 B) | CONTINUE NEEDS RERUN (+11081%, +0 B) | WINS (-94%, -32 B) | WINS (-94%, -32 B) | CONTINUE NEEDS RERUN (+12079%, +0 B) | CONTINUE NEEDS RERUN (+13302%, +0 B) | Struct +15008%, UnionCustom +13302%, Union +12079%, ReadonlyStruct +11081% |
| CreatingValueOutcome | 0.3095 / 0 | CONTINUE NEEDS RERUN (+23963%, +0 B) | WINS (+2%, +0 B) | CONTINUE NEEDS RERUN (+242%, +0 B) | WINS (-95%, -40 B) | WINS (-96%, -40 B) | CONTINUE NEEDS RERUN (+11356%, +0 B) | WINS (+2%, +0 B) | RecordStruct +23963%, Union +11356%, ReadonlyStruct +242% |
| GettingErrorsValueOutcome (ErrorsCount=1) | 0.2110 / 0 | WINS (-19%, +0 B) | WINS (-11%, +0 B) | WINS (-9%, +0 B) | WINS (-12%, +0 B) | WINS (-30%, +0 B) | WINS (-59%, +0 B) | WINS (+5%, +0 B) | none |
| GettingErrorsValueOutcome (ErrorsCount=5) | 0.2456 / 0 | WINS (+1%, +0 B) | WINS (-12%, +0 B) | WINS (+2%, +0 B) | WINS (-0%, +0 B) | WINS (-2%, +0 B) | WINS (-52%, +0 B) | WINS (+2%, +0 B) | none |
| GettingErrorsVoidOutcome (ErrorsCount=1) | 0.3275 / 0 | WINS (-32%, +0 B) | WINS (-41%, +0 B) | CONTINUE NEEDS RERUN (+5%, +0 B) | WINS (-24%, +0 B) | WINS (-17%, +0 B) | WINS (-41%, +0 B) | WINS (+0%, +0 B) | ReadonlyStruct +5% |
| GettingErrorsVoidOutcome (ErrorsCount=5) | 0.3161 / 0 | WINS (-43%, +0 B) | WINS (-43%, +0 B) | WINS (-9%, +0 B) | WINS (-22%, +0 B) | WINS (-26%, +0 B) | WINS (-42%, +0 B) | WINS (-10%, +0 B) | none |
| GettingValueOutcome | 0.5570 / 0 | LIMIT (+3%, +0 B) | WINS (-1%, +0 B) | LIMIT (+88%, +0 B) | WINS (-40%, +0 B) | WINS (-43%, +0 B) | WINS (-78%, +0 B) | WINS (+2%, +0 B) | ReadonlyStruct +88%, RecordStruct +3% |
| ImplicitFromArrayValueOutcome | 19.59 / 64 | WINS (-1%, +0 B) | WINS (+2%, +0 B) | WINS (+0%, +0 B) | WINS (-33%, -40 B) | WINS (-33%, -40 B) | WINS (-24%, -24 B) | WINS (+1%, +0 B) | none |
| ImplicitFromArrayVoidOutcome | 8.34 / 64 | WINS (-2%, +0 B) | WINS (+2%, +0 B) | WINS (-1%, +0 B) | WINS (-38%, -32 B) | WINS (-38%, -32 B) | WINS (-37%, -24 B) | WINS (-2%, +0 B) | none |
| ImplicitFromErrorValueOutcome | 8.70 / 32 | WINS (+0%, +0 B) | WINS (-1%, +0 B) | CONTINUE CONFIRMED (+5%, +0 B) | WINS (-44%, -40 B) | WINS (-44%, -40 B) | WINS (-35%, -24 B) | WINS (+1%, +0 B) | ReadonlyStruct +5% |
| ImplicitFromErrorVoidOutcome | 5.88 / 32 | CONTINUE CONFIRMED (+9%, +0 B) | CONTINUE CONFIRMED (+5%, +0 B) | CONTINUE CONFIRMED (+6%, +0 B) | WINS (-52%, -32 B) | WINS (-51%, -32 B) | WINS (-46%, -24 B) | CONTINUE CONFIRMED (+6%, +0 B) | RecordStruct +9%, ReadonlyStruct +6%, UnionCustom +6%, Struct +5% |
| ImplicitFromListValueOutcome | 12.12 / 64 | WINS (-2%, +0 B) | WINS (-8%, +0 B) | WINS (-5%, +0 B) | WINS (-32%, -40 B) | WINS (-33%, -40 B) | WINS (-26%, -24 B) | WINS (-6%, +0 B) | none |
| ImplicitFromListVoidOutcome | 13.48 / 64 | WINS (-7%, +0 B) | WINS (-4%, +0 B) | WINS (-9%, +0 B) | WINS (-39%, -32 B) | WINS (-39%, -32 B) | WINS (-33%, -24 B) | WINS (-4%, +0 B) | none |
| ImplicitFromSpanValueOutcome | 17.43 / 64 | WINS (-3%, +0 B) | WINS (-4%, +0 B) | WINS (-5%, +0 B) | WINS (-35%, -40 B) | WINS (-36%, -40 B) | WINS (-28%, -24 B) | WINS (-1%, +0 B) | none |
| ImplicitFromSpanVoidOutcome | 14.51 / 64 | WINS (-1%, +0 B) | WINS (-3%, +0 B) | WINS (+3%, +0 B) | WINS (-34%, -32 B) | WINS (-33%, -32 B) | WINS (-30%, -24 B) | WINS (-1%, +0 B) | none |
| SwitchingMixedValueOutcome (SuccessPercent=50) | 1.37 / 0 | WINS (-57%, +0 B) | WINS (-53%, +0 B) | WINS (-57%, +0 B) | WINS (-59%, +0 B) | WINS (-53%, +0 B) | WINS (-56%, +0 B) | WINS (-60%, +0 B) | none |
| SwitchingMixedValueOutcome (SuccessPercent=90) | 0.8072 / 0 | WINS (-33%, +0 B) | WINS (-30%, +0 B) | WINS (-32%, +0 B) | WINS (-45%, +0 B) | WINS (-35%, +0 B) | WINS (-67%, +0 B) | WINS (-47%, +0 B) | none |
| SwitchingMixedValueOutcome (SuccessPercent=99) | 0.6766 / 0 | WINS (-3%, +0 B) | WINS (-2%, +0 B) | WINS (-3%, +0 B) | WINS (-36%, +0 B) | WINS (-31%, +0 B) | WINS (-70%, +0 B) | WINS (-46%, +0 B) | none |
| SwitchingMixedVoidOutcome (SuccessPercent=50) | 1.41 / 0 | WINS (-58%, +0 B) | WINS (-58%, +0 B) | WINS (-61%, +0 B) | WINS (-60%, +0 B) | WINS (-60%, +0 B) | CONTINUE CONFIRMED (+55%, +0 B) | WINS (-64%, +0 B) | Union +55% |
| SwitchingMixedVoidOutcome (SuccessPercent=90) | 1.58 / 0 | WINS (-49%, +0 B) | WINS (-49%, +0 B) | WINS (-56%, +0 B) | WINS (-53%, +0 B) | WINS (-50%, +0 B) | CONTINUE CONFIRMED (+149%, +0 B) | WINS (-57%, +0 B) | Union +149% |
| SwitchingMixedVoidOutcome (SuccessPercent=99) | 1.64 / 0 | WINS (-46%, +0 B) | WINS (-46%, +0 B) | WINS (-54%, +0 B) | WINS (-50%, +0 B) | WINS (-46%, +0 B) | CONTINUE CONFIRMED (+190%, +0 B) | WINS (-54%, +0 B) | Union +190% |
| SwitchingValueOutcome (Success=False) | 0.9818 / 0 | WINS (-77%, +0 B) | WINS (-76%, +0 B) | WINS (-75%, +0 B) | WINS (-77%, +0 B) | WINS (-75%, +0 B) | WINS (-67%, +0 B) | WINS (-80%, +0 B) | none |
| SwitchingValueOutcome (Success=True) | 0.3623 / 0 | WINS (-48%, +0 B) | WINS (-2%, +0 B) | WINS (+3%, +0 B) | WINS (+2%, +0 B) | WINS (+1%, +0 B) | WINS (-78%, +0 B) | WINS (-47%, +0 B) | none |
| SwitchingVoidOutcome (Success=False) | 0.2409 / 0 | WINS (-89%, +0 B) | WINS (-89%, +0 B) | WINS (-89%, +0 B) | WINS (-89%, +0 B) | WINS (-89%, +0 B) | WINS (-6%, +0 B) | WINS (-89%, +0 B) | none |
| SwitchingVoidOutcome (Success=True) | 0.2388 / 0 | WINS (-88%, +0 B) | WINS (-87%, +0 B) | WINS (-88%, +0 B) | WINS (-89%, +0 B) | WINS (-89%, +0 B) | CONTINUE NEEDS RERUN (+34%, +0 B) | WINS (-87%, +0 B) | Union +34% |
| TryGettingErrorsValueOutcome (ErrorsCount=1) | 0.0000 / 0 | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (-100%, +0 B) | none |
| TryGettingErrorsValueOutcome (ErrorsCount=5) | 0.0097 / 0 | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (+127%, +0 B) | WINS (-100%, +0 B) | none |
| TryGettingErrorsVoidOutcome (ErrorsCount=1) | 0.2647 / 0 | WINS (-90%, +0 B) | WINS (-90%, +0 B) | WINS (-89%, +0 B) | WINS (-89%, +0 B) | WINS (-89%, +0 B) | CONTINUE NEEDS RERUN (+37774%, +0 B) | WINS (-90%, +0 B) | Union +37774% |
| TryGettingErrorsVoidOutcome (ErrorsCount=5) | 0.2802 / 0 | WINS (-90%, +0 B) | WINS (-90%, +0 B) | WINS (-89%, +0 B) | WINS (-89%, +0 B) | WINS (-89%, +0 B) | CONTINUE NEEDS RERUN (+7921%, +0 B) | WINS (-90%, +0 B) | Union +7921% |
| TryGettingValueOutcome | 0.5705 / 0 | CONTINUE NEEDS RERUN (+3%, +0 B) | CONTINUE NEEDS RERUN (+97%, +0 B) | WINS (-22%, +0 B) | WINS (+12%, +0 B) | WINS (-30%, +0 B) | WINS (-73%, +0 B) | CONTINUE NEEDS RERUN (+96%, +0 B) | Struct +97%, UnionCustom +96%, RecordStruct +3% |

WINS: 311, CONTINUE: 37, LIMIT: 2

LIMIT cells: the `GettingValue` row (same instructions as Struct, see `limits.md` item 1).

Rows still CONTINUE, worst first:

- TryGettingErrorsVoidOutcome ErrorsCount=1 vs Union: +37774% (NEEDS RERUN)
- CreatingValueOutcome vs RecordStruct: +23963% (NEEDS RERUN)
- CheckingHasValueValueOutcome Success=False vs RecordStruct: +16479% (NEEDS RERUN)
- CreatingSuccessVoidOutcome vs Struct: +15008% (NEEDS RERUN)
- CreatingSuccessVoidOutcome vs UnionCustom: +13302% (NEEDS RERUN)
- CreatingSuccessVoidOutcome vs Union: +12079% (NEEDS RERUN)
- CreatingValueOutcome vs Union: +11356% (NEEDS RERUN)
- CreatingSuccessVoidOutcome vs ReadonlyStruct: +11081% (NEEDS RERUN)
- TryGettingErrorsVoidOutcome ErrorsCount=5 vs Union: +7921% (NEEDS RERUN)
- CheckingHasValueValueOutcome Success=False vs RecordClass: +1156% (NEEDS RERUN)
- CheckingHasValueValueOutcome Success=False vs Union: +996% (NEEDS RERUN)
- CheckingHasValueValueOutcome Success=False vs Struct: +800% (NEEDS RERUN)
- CheckingHasValueValueOutcome Success=False vs ReadonlyStruct: +788% (NEEDS RERUN)
- CheckingHasValueValueOutcome Success=False vs Class: +603% (NEEDS RERUN)
- CheckingIsSuccessValueOutcome Success=False vs RecordStruct: +403% (NEEDS RERUN)
- CreatingValueOutcome vs ReadonlyStruct: +242% (NEEDS RERUN)
- SwitchingMixedVoidOutcome SuccessPercent=99 vs Union: +190% (CONFIRMED)
- SwitchingMixedVoidOutcome SuccessPercent=90 vs Union: +149% (CONFIRMED)
- TryGettingValueOutcome vs Struct: +97% (NEEDS RERUN)
- TryGettingValueOutcome vs UnionCustom: +96% (NEEDS RERUN)
- GettingValueOutcome vs ReadonlyStruct: +88% (NEEDS RERUN)
- CheckingHasValueVoidOutcome Success=True vs Struct: +58% (NEEDS RERUN)
- SwitchingMixedVoidOutcome SuccessPercent=50 vs Union: +55% (CONFIRMED)
- CheckingHasValueVoidOutcome Success=False vs RecordClass: +50% (NEEDS RERUN)
- CheckingHasValueVoidOutcome Success=False vs UnionCustom: +38% (NEEDS RERUN)
