# Status: Extreme against every other variation

Source: CI run 50687840172 (PR #6, commit 75e6794: plan item 3, `AggressiveInlining` on `TryGetValue`). Run 50687834782 on the same commit gives 235 WINS / 73 CONTINUE; the reference run 50658489242 (commit 25a2e47, before item 3) gives 210 WINS / 98 CONTINUE. Rules: WINS = Extreme is faster, equal, or the difference is IRRELEVANT (inside the noise, under 3 %). CONTINUE = Extreme loses and there are techniques left to try (NEEDS RERUN or CONFIRMED, see `analysis.md`). LIMIT = no improvement is possible, with proof in `limits.md`; nothing is marked LIMIT yet.

Each cell shows the delta of Extreme against that variation: Mean in % and Allocated in B (positive = Extreme is slower or allocates more). `UnionCustom` is the baseline. Every cell compares inside one class of one run, so it is valid even though GitHub gives each job a different CPU. Most remaining CONTINUE cells are NEEDS RERUN rows under 1 ns, where one run proves nothing.

Caveat: the workflow runs with tiering and PGO off. Without them the JIT does not inline the un-hinted `TryGetValue` of the other variations, so Extreme's lead on `Switching*` and `TryGetting*` may be smaller under default runtime settings (plan item 17).

| Scenario | Extreme (ns / B) | RecordStruct | Struct | ReadonlyStruct | Class | RecordClass | Union | UnionCustom | Loses to |
|---|---|---|---|---|---|---|---|---|---|
| CheckingHasValueValueOutcome (Success=False) | 0.3340 / 0 | WINS (+0%, +0 B) | CONTINUE NEEDS RERUN (+1361%, +0 B) | CONTINUE NEEDS RERUN (+46381%, +0 B) | CONTINUE NEEDS RERUN (+582%, +0 B) | CONTINUE NEEDS RERUN (+1301%, +0 B) | CONTINUE NEEDS RERUN (+1288%, +0 B) | WINS (-1%, +0 B) | ReadonlyStruct +46381%, Struct +1361%, RecordClass +1301%, Union +1288%, Class +582% |
| CheckingHasValueValueOutcome (Success=True) | 0.0202 / 0 | WINS (-31%, +0 B) | WINS (-10%, +0 B) | WINS (+10%, +0 B) | WINS (+0%, +0 B) | WINS (-42%, +0 B) | WINS (-15%, +0 B) | WINS (-33%, +0 B) | none |
| CheckingHasValueVoidOutcome (Success=False) | 0.1470 / 0 | WINS (+5%, +0 B) | WINS (-6%, +0 B) | WINS (+4%, +0 B) | WINS (-46%, +0 B) | WINS (-46%, +0 B) | CONTINUE NEEDS RERUN (+43%, +0 B) | WINS (-2%, +0 B) | Union +43% |
| CheckingHasValueVoidOutcome (Success=True) | 0.1416 / 0 | WINS (-6%, +0 B) | WINS (-5%, +0 B) | WINS (-5%, +0 B) | WINS (-46%, +0 B) | WINS (-47%, +0 B) | CONTINUE NEEDS RERUN (+28%, +0 B) | WINS (-1%, +0 B) | Union +28% |
| CheckingIsSuccessValueOutcome (Success=False) | 0.0067 / 0 | WINS (-90%, +0 B) | WINS (+41%, +0 B) | WINS (+2556%, +0 B) | WINS (-72%, +0 B) | WINS (+0%, +0 B) | WINS (-100%, +0 B) | WINS (-62%, +0 B) | none |
| CheckingIsSuccessValueOutcome (Success=True) | 0.0169 / 0 | WINS (+0%, +0 B) | WINS (-29%, +0 B) | CONTINUE NEEDS RERUN (+11920%, +0 B) | WINS (-48%, +0 B) | CONTINUE NEEDS RERUN (+10026%, +0 B) | WINS (-98%, +0 B) | WINS (+315%, +0 B) | ReadonlyStruct +11920%, RecordClass +10026% |
| CheckingIsSuccessVoidOutcome (Success=False) | 0.0182 / 0 | WINS (+0%, +0 B) | WINS (+2%, +0 B) | WINS (+1%, +0 B) | WINS (-12%, +0 B) | WINS (-2%, +0 B) | WINS (-13%, +0 B) | CONTINUE NEEDS RERUN (+4%, +0 B) | UnionCustom +4% |
| CheckingIsSuccessVoidOutcome (Success=True) | 0.0184 / 0 | WINS (+2%, +0 B) | CONTINUE NEEDS RERUN (+4%, +0 B) | WINS (+3%, +0 B) | WINS (-1%, +0 B) | WINS (+1%, +0 B) | WINS (+1%, +0 B) | WINS (+2%, +0 B) | Struct +4% |
| CreatingErrorValueOutcome | 8.14 / 32 | CONTINUE CONFIRMED (+9%, +0 B) | WINS (-3%, +0 B) | WINS (-1%, +0 B) | WINS (-45%, -40 B) | WINS (-45%, -40 B) | WINS (-37%, -24 B) | CONTINUE NEEDS RERUN (+4%, +0 B) | RecordStruct +9%, UnionCustom +4% |
| CreatingErrorVoidOutcome | 7.14 / 32 | WINS (+0%, +0 B) | WINS (+1%, +0 B) | CONTINUE CONFIRMED (+16%, +0 B) | WINS (-50%, -32 B) | WINS (-51%, -32 B) | WINS (-45%, -24 B) | CONTINUE CONFIRMED (+16%, +0 B) | ReadonlyStruct +16%, UnionCustom +16% |
| CreatingErrorsFromArrayValueOutcome | 32.66 / 64 | CONTINUE CONFIRMED (+85%, +0 B) | CONTINUE CONFIRMED (+85%, +0 B) | CONTINUE CONFIRMED (+82%, +0 B) | CONTINUE CONFIRMED (+13%, -40 B) | CONTINUE CONFIRMED (+16%, -40 B) | CONTINUE CONFIRMED (+30%, -24 B) | CONTINUE CONFIRMED (+81%, +0 B) | Struct +85%, RecordStruct +85%, ReadonlyStruct +82%, UnionCustom +81%, Union +30%, RecordClass +16%, Class +13% |
| CreatingErrorsFromArrayVoidOutcome | 16.82 / 64 | CONTINUE CONFIRMED (+92%, +0 B) | CONTINUE CONFIRMED (+97%, +0 B) | CONTINUE CONFIRMED (+98%, +0 B) | CONTINUE CONFIRMED (+23%, -32 B) | CONTINUE CONFIRMED (+16%, -32 B) | CONTINUE CONFIRMED (+32%, -24 B) | CONTINUE CONFIRMED (+89%, +0 B) | ReadonlyStruct +98%, Struct +97%, RecordStruct +92%, UnionCustom +89%, Union +32%, Class +23%, RecordClass +16% |
| CreatingErrorsFromHashSetValueOutcome | 81.82 / 104 | WINS (-5%, +0 B) | WINS (-3%, +0 B) | WINS (-0%, +0 B) | WINS (-8%, -40 B) | WINS (-9%, -40 B) | WINS (-4%, -24 B) | WINS (-2%, +0 B) | none |
| CreatingErrorsFromHashSetVoidOutcome | 97.11 / 104 | WINS (-6%, +0 B) | WINS (-3%, +0 B) | WINS (-7%, +0 B) | WINS (-13%, -32 B) | WINS (-13%, -32 B) | WINS (-11%, -24 B) | WINS (-6%, +0 B) | none |
| CreatingErrorsFromImmutableArrayValueOutcome | 0.0160 / 0 | WINS (+0%, +0 B) | WINS (+0%, +0 B) | WINS (-76%, +0 B) | WINS (-100%, -40 B) | WINS (-100%, -40 B) | WINS (-100%, -24 B) | CONTINUE NEEDS RERUN (+558%, +0 B) | UnionCustom +558% |
| CreatingErrorsFromImmutableArrayVoidOutcome | 0.0028 / 0 | WINS (+902%, +0 B) | WINS (-48%, +0 B) | WINS (+75%, +0 B) | WINS (-100%, -32 B) | WINS (-100%, -32 B) | WINS (-100%, -24 B) | WINS (-19%, +0 B) | none |
| CreatingErrorsFromLazyValueOutcome | 44.97 / 64 | WINS (-29%, +0 B) | WINS (-19%, +0 B) | WINS (-27%, +0 B) | WINS (-36%, -40 B) | WINS (-36%, -40 B) | WINS (-32%, -24 B) | WINS (-22%, +0 B) | none |
| CreatingErrorsFromLazyVoidOutcome | 58.67 / 64 | WINS (-21%, +0 B) | WINS (-22%, +0 B) | WINS (-22%, +0 B) | WINS (-28%, -32 B) | WINS (-31%, -32 B) | WINS (-29%, -24 B) | WINS (-20%, +0 B) | none |
| CreatingErrorsFromListValueOutcome | 11.85 / 64 | WINS (-4%, +0 B) | WINS (-13%, +0 B) | WINS (-10%, +0 B) | WINS (-35%, -40 B) | WINS (-35%, -40 B) | WINS (-30%, -24 B) | WINS (-6%, +0 B) | none |
| CreatingErrorsFromListVoidOutcome | 14.24 / 64 | WINS (-5%, +0 B) | WINS (-2%, +0 B) | WINS (-5%, +0 B) | WINS (-38%, -32 B) | WINS (-38%, -32 B) | WINS (-31%, -24 B) | WINS (-1%, +0 B) | none |
| CreatingSuccessVoidOutcome | 0.2214 / 0 | WINS (+0%, +0 B) | CONTINUE NEEDS RERUN (+6408%, +0 B) | CONTINUE NEEDS RERUN (+5031%, +0 B) | WINS (-93%, -32 B) | WINS (-94%, -32 B) | CONTINUE NEEDS RERUN (+8488%, +0 B) | CONTINUE NEEDS RERUN (+9841%, +0 B) | UnionCustom +9841%, Union +8488%, Struct +6408%, ReadonlyStruct +5031% |
| CreatingValueOutcome | 0.3012 / 0 | CONTINUE NEEDS RERUN (+127%, +0 B) | CONTINUE NEEDS RERUN (+118%, +0 B) | CONTINUE NEEDS RERUN (+33%, +0 B) | WINS (-96%, -40 B) | WINS (-96%, -40 B) | CONTINUE NEEDS RERUN (+8040%, +0 B) | WINS (-3%, +0 B) | Union +8040%, RecordStruct +127%, Struct +118%, ReadonlyStruct +33% |
| GettingErrorsValueOutcome (ErrorsCount=1) | 0.9367 / 0 | CONTINUE NEEDS RERUN (+34%, +0 B) | WINS (-2%, +0 B) | CONTINUE NEEDS RERUN (+44%, +0 B) | WINS (-4%, +0 B) | WINS (-2%, +0 B) | WINS (-40%, +0 B) | WINS (-2%, +0 B) | ReadonlyStruct +44%, RecordStruct +34% |
| GettingErrorsValueOutcome (ErrorsCount=5) | 0.9378 / 0 | CONTINUE NEEDS RERUN (+32%, +0 B) | WINS (+0%, +0 B) | WINS (-12%, +0 B) | WINS (-4%, +0 B) | WINS (-1%, +0 B) | CONTINUE NEEDS RERUN (+9%, +0 B) | WINS (-1%, +0 B) | RecordStruct +32%, Union +9% |
| GettingErrorsVoidOutcome (ErrorsCount=1) | 0.9076 / 0 | WINS (-1%, +0 B) | WINS (-28%, +0 B) | WINS (-3%, +0 B) | WINS (-9%, +0 B) | WINS (-1%, +0 B) | WINS (-29%, +0 B) | WINS (+1%, +0 B) | none |
| GettingErrorsVoidOutcome (ErrorsCount=5) | 0.9465 / 0 | WINS (+8%, +0 B) | WINS (-20%, +0 B) | WINS (+9%, +0 B) | WINS (+4%, +0 B) | WINS (+7%, +0 B) | WINS (-20%, +0 B) | WINS (+4%, +0 B) | none |
| GettingValueOutcome | 0.5609 / 0 | WINS (-0%, +0 B) | WINS (-22%, +0 B) | WINS (-19%, +0 B) | WINS (-38%, +0 B) | WINS (-26%, +0 B) | WINS (-80%, +0 B) | CONTINUE NEEDS RERUN (+93%, +0 B) | UnionCustom +93% |
| ImplicitFromArrayValueOutcome | 23.28 / 64 | CONTINUE CONFIRMED (+83%, +0 B) | CONTINUE CONFIRMED (+81%, +0 B) | CONTINUE CONFIRMED (+72%, +0 B) | CONTINUE CONFIRMED (+18%, -40 B) | CONTINUE CONFIRMED (+19%, -40 B) | CONTINUE CONFIRMED (+29%, -24 B) | CONTINUE CONFIRMED (+75%, +0 B) | RecordStruct +83%, Struct +81%, UnionCustom +75%, ReadonlyStruct +72%, Union +29%, RecordClass +19%, Class +18% |
| ImplicitFromArrayVoidOutcome | 16.04 / 64 | CONTINUE CONFIRMED (+94%, +0 B) | CONTINUE CONFIRMED (+105%, +0 B) | CONTINUE CONFIRMED (+110%, +0 B) | CONTINUE CONFIRMED (+18%, -32 B) | CONTINUE CONFIRMED (+14%, -32 B) | CONTINUE CONFIRMED (+22%, -24 B) | CONTINUE CONFIRMED (+89%, +0 B) | ReadonlyStruct +110%, Struct +105%, RecordStruct +94%, UnionCustom +89%, Union +22%, Class +18%, RecordClass +14% |
| ImplicitFromErrorValueOutcome | 5.01 / 32 | WINS (-4%, +0 B) | WINS (-5%, +0 B) | WINS (-3%, +0 B) | WINS (-50%, -40 B) | WINS (-51%, -40 B) | WINS (-43%, -24 B) | WINS (-2%, +0 B) | none |
| ImplicitFromErrorVoidOutcome | 5.96 / 32 | CONTINUE NEEDS RERUN (+4%, +0 B) | WINS (+1%, +0 B) | CONTINUE NEEDS RERUN (+3%, +0 B) | WINS (-59%, -32 B) | WINS (-59%, -32 B) | WINS (-56%, -24 B) | CONTINUE NEEDS RERUN (+3%, +0 B) | RecordStruct +4%, UnionCustom +3%, ReadonlyStruct +3% |
| ImplicitFromListValueOutcome | 16.90 / 64 | WINS (-2%, +0 B) | WINS (-6%, +0 B) | WINS (-3%, +0 B) | WINS (-32%, -40 B) | WINS (-33%, -40 B) | WINS (-25%, -24 B) | WINS (-5%, +0 B) | none |
| ImplicitFromListVoidOutcome | 14.76 / 64 | CONTINUE NEEDS RERUN (+3%, +0 B) | WINS (+1%, +0 B) | WINS (-0%, +0 B) | WINS (-40%, -32 B) | WINS (-37%, -32 B) | WINS (-30%, -24 B) | WINS (+1%, +0 B) | RecordStruct +3% |
| ImplicitFromSpanValueOutcome | 16.34 / 64 | WINS (-2%, +0 B) | WINS (+0%, +0 B) | WINS (+1%, +0 B) | WINS (-39%, -40 B) | WINS (-39%, -40 B) | WINS (-30%, -24 B) | WINS (+3%, +0 B) | none |
| ImplicitFromSpanVoidOutcome | 15.65 / 64 | WINS (+2%, +0 B) | CONTINUE CONFIRMED (+5%, +0 B) | WINS (+2%, +0 B) | WINS (-40%, -32 B) | WINS (-40%, -32 B) | WINS (-34%, -24 B) | WINS (-1%, +0 B) | Struct +5% |
| SwitchingValueOutcome (Success=False) | 0.3398 / 0 | WINS (-83%, +0 B) | WINS (-83%, +0 B) | WINS (-83%, +0 B) | WINS (-83%, +0 B) | WINS (-83%, +0 B) | WINS (-75%, +0 B) | WINS (-85%, +0 B) | none |
| SwitchingValueOutcome (Success=True) | 0.3175 / 0 | CONTINUE NEEDS RERUN (+2788%, +0 B) | CONTINUE NEEDS RERUN (+5587%, +0 B) | CONTINUE NEEDS RERUN (+4690%, +0 B) | CONTINUE NEEDS RERUN (+49%, +0 B) | CONTINUE NEEDS RERUN (+360%, +0 B) | WINS (-64%, +0 B) | WINS (-25%, +0 B) | Struct +5587%, ReadonlyStruct +4690%, RecordStruct +2788%, RecordClass +360%, Class +49% |
| SwitchingVoidOutcome (Success=False) | 0.9467 / 0 | WINS (-70%, +0 B) | WINS (-70%, +0 B) | WINS (-70%, +0 B) | WINS (-75%, +0 B) | WINS (-75%, +0 B) | CONTINUE NEEDS RERUN (+43%, +0 B) | WINS (-77%, +0 B) | Union +43% |
| SwitchingVoidOutcome (Success=True) | 0.6235 / 0 | WINS (-82%, +0 B) | WINS (-82%, +0 B) | WINS (-82%, +0 B) | WINS (-83%, +0 B) | WINS (-85%, +0 B) | CONTINUE NEEDS RERUN (+97%, +0 B) | WINS (-85%, +0 B) | Union +97% |
| TryGettingErrorsValueOutcome (ErrorsCount=1) | 0.6230 / 0 | WINS (-80%, +0 B) | WINS (-80%, +0 B) | WINS (-83%, +0 B) | WINS (-82%, +0 B) | WINS (-82%, +0 B) | CONTINUE NEEDS RERUN (+3149%, +0 B) | WINS (-83%, +0 B) | Union +3149% |
| TryGettingErrorsValueOutcome (ErrorsCount=5) | 0.6269 / 0 | WINS (-80%, +0 B) | WINS (-80%, +0 B) | WINS (-83%, +0 B) | WINS (-95%, +0 B) | WINS (-82%, +0 B) | CONTINUE NEEDS RERUN (+5189%, +0 B) | WINS (-83%, +0 B) | Union +5189% |
| TryGettingErrorsVoidOutcome (ErrorsCount=1) | 0.0020 / 0 | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (+577%, +0 B) | WINS (-100%, +0 B) | none |
| TryGettingErrorsVoidOutcome (ErrorsCount=5) | 0.0005 / 0 | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (-100%, +0 B) | WINS (-93%, +0 B) | WINS (-100%, +0 B) | none |
| TryGettingValueOutcome | 1.33 / 0 | CONTINUE CONFIRMED (+41%, +0 B) | CONTINUE CONFIRMED (+42%, +0 B) | CONTINUE CONFIRMED (+42%, +0 B) | CONTINUE CONFIRMED (+6%, +0 B) | CONTINUE CONFIRMED (+42%, +0 B) | WINS (-47%, +0 B) | CONTINUE CONFIRMED (+40%, +0 B) | ReadonlyStruct +42%, RecordClass +42%, Struct +42%, RecordStruct +41%, UnionCustom +40%, Class +6% |

WINS: 231, CONTINUE: 77, LIMIT: 0

Rows still CONTINUE, worst first:

- CheckingHasValueValueOutcome Success=False vs ReadonlyStruct: +46381% (NEEDS RERUN)
- CheckingIsSuccessValueOutcome Success=True vs ReadonlyStruct: +11920% (NEEDS RERUN)
- CheckingIsSuccessValueOutcome Success=True vs RecordClass: +10026% (NEEDS RERUN)
- CreatingSuccessVoidOutcome vs UnionCustom: +9841% (NEEDS RERUN)
- CreatingSuccessVoidOutcome vs Union: +8488% (NEEDS RERUN)
- CreatingValueOutcome vs Union: +8040% (NEEDS RERUN)
- CreatingSuccessVoidOutcome vs Struct: +6408% (NEEDS RERUN)
- SwitchingValueOutcome Success=True vs Struct: +5587% (NEEDS RERUN)
- TryGettingErrorsValueOutcome ErrorsCount=5 vs Union: +5189% (NEEDS RERUN)
- CreatingSuccessVoidOutcome vs ReadonlyStruct: +5031% (NEEDS RERUN)
- SwitchingValueOutcome Success=True vs ReadonlyStruct: +4690% (NEEDS RERUN)
- TryGettingErrorsValueOutcome ErrorsCount=1 vs Union: +3149% (NEEDS RERUN)
- SwitchingValueOutcome Success=True vs RecordStruct: +2788% (NEEDS RERUN)
- CheckingHasValueValueOutcome Success=False vs Struct: +1361% (NEEDS RERUN)
- CheckingHasValueValueOutcome Success=False vs RecordClass: +1301% (NEEDS RERUN)
- CheckingHasValueValueOutcome Success=False vs Union: +1288% (NEEDS RERUN)
- CheckingHasValueValueOutcome Success=False vs Class: +582% (NEEDS RERUN)
- CreatingErrorsFromImmutableArrayValueOutcome vs UnionCustom: +558% (NEEDS RERUN)
- SwitchingValueOutcome Success=True vs RecordClass: +360% (NEEDS RERUN)
- CreatingValueOutcome vs RecordStruct: +127% (NEEDS RERUN)
- CreatingValueOutcome vs Struct: +118% (NEEDS RERUN)
- ImplicitFromArrayVoidOutcome vs ReadonlyStruct: +110% (CONFIRMED)
- ImplicitFromArrayVoidOutcome vs Struct: +105% (CONFIRMED)
- CreatingErrorsFromArrayVoidOutcome vs ReadonlyStruct: +98% (CONFIRMED)
- SwitchingVoidOutcome Success=True vs Union: +97% (NEEDS RERUN)
