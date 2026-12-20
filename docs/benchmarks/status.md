# Status: Extreme against every other variation

Source: CI run 50646967104 (see `report.md`). Rules: WINS = Extreme is faster, equal, or the difference is IRRELEVANT (inside the noise, under 3 %). CONTINUE = Extreme loses and there are techniques left to try (NEEDS RERUN or CONFIRMED, see `analysis.md`). LIMIT = no improvement is possible, with proof in `limits.md`; nothing is marked LIMIT yet, because no technique has been tried.

Plan item 1 (one state byte) was tried and reverted (no gain, see `plan.md`), so the cells still describe run 50646967104 and the current code.

Each cell shows the delta of Extreme against that variation: Mean in % and Allocated in B (positive = Extreme is slower or allocates more). `UnionCustom` is the baseline.

| Scenario | Extreme (ns / B) | RecordStruct | Struct | ReadonlyStruct | Class | RecordClass | Union | UnionCustom | Loses to |
|---|---|---|---|---|---|---|---|---|---|
| CheckingHasValueValueOutcome (Success=False) | 0.1801 / 0 | CONTINUE NEEDS RERUN (+53%, +0 B) | CONTINUE NEEDS RERUN (+30%, +0 B) | CONTINUE NEEDS RERUN (+38%, +0 B) | WINS (-32%, +0 B) | WINS (-31%, +0 B) | CONTINUE NEEDS RERUN (+59%, +0 B) | WINS (-3%, +0 B) | Union +59%, RecordStruct +53%, ReadonlyStruct +38%, Struct +30% |
| CheckingHasValueValueOutcome (Success=True) | 0.1858 / 0 | CONTINUE NEEDS RERUN (+43%, +0 B) | CONTINUE NEEDS RERUN (+35%, +0 B) | CONTINUE NEEDS RERUN (+41%, +0 B) | WINS (-27%, +0 B) | WINS (-28%, +0 B) | CONTINUE NEEDS RERUN (+173%, +0 B) | WINS (+1%, +0 B) | Union +173%, RecordStruct +43%, ReadonlyStruct +41%, Struct +35% |
| CheckingHasValueVoidOutcome (Success=False) | 0.1627 / 0 | CONTINUE NEEDS RERUN (+37%, +0 B) | CONTINUE NEEDS RERUN (+12%, +0 B) | CONTINUE NEEDS RERUN (+16%, +0 B) | WINS (-28%, +0 B) | WINS (-40%, +0 B) | WINS (-99%, +0 B) | CONTINUE NEEDS RERUN (+13%, +0 B) | RecordStruct +37%, ReadonlyStruct +16%, UnionCustom +13%, Struct +12% |
| CheckingHasValueVoidOutcome (Success=True) | 0.1871 / 0 | CONTINUE NEEDS RERUN (+31%, +0 B) | CONTINUE NEEDS RERUN (+15%, +0 B) | CONTINUE NEEDS RERUN (+28%, +0 B) | WINS (-30%, +0 B) | WINS (-30%, +0 B) | CONTINUE NEEDS RERUN (+175%, +0 B) | CONTINUE NEEDS RERUN (+35%, +0 B) | Union +175%, UnionCustom +35%, RecordStruct +31%, ReadonlyStruct +28%, Struct +15% |
| CheckingIsSuccessValueOutcome (Success=False) | 0.1393 / 0 | CONTINUE NEEDS RERUN (+40%, +0 B) | WINS (-6%, +0 B) | WINS (+0%, +0 B) | WINS (-53%, +0 B) | WINS (-48%, +0 B) | WINS (-90%, +0 B) | WINS (-4%, +0 B) | RecordStruct +40% |
| CheckingIsSuccessValueOutcome (Success=True) | 0.1450 / 0 | CONTINUE NEEDS RERUN (+8%, +0 B) | WINS (-2%, +0 B) | WINS (+2%, +0 B) | WINS (-34%, +0 B) | WINS (-49%, +0 B) | WINS (-92%, +0 B) | CONTINUE NEEDS RERUN (+6%, +0 B) | RecordStruct +8%, UnionCustom +6% |
| CheckingIsSuccessVoidOutcome (Success=False) | 0.0197 / 0 | WINS (+126%, +0 B) | WINS (+41%, +0 B) | WINS (+30%, +0 B) | CONTINUE NEEDS RERUN (+367%, +0 B) | CONTINUE NEEDS RERUN (+27787%, +0 B) | WINS (+18%, +0 B) | CONTINUE NEEDS RERUN (+596%, +0 B) | RecordClass +27787%, UnionCustom +596%, Class +367% |
| CheckingIsSuccessVoidOutcome (Success=True) | 0.0003 / 0 | WINS (-93%, +0 B) | WINS (+0%, +0 B) | WINS (-94%, +0 B) | WINS (-79%, +0 B) | WINS (-56%, +0 B) | WINS (+0%, +0 B) | WINS (+0%, +0 B) | none |
| CreatingErrorValueOutcome | 6.86 / 32 | WINS (-7%, +0 B) | WINS (-10%, +0 B) | WINS (-4%, +0 B) | WINS (-49%, -40 B) | WINS (-49%, -40 B) | WINS (-37%, -24 B) | WINS (-3%, +0 B) | none |
| CreatingErrorVoidOutcome | 5.77 / 32 | CONTINUE NEEDS RERUN (+5%, +0 B) | WINS (+2%, +0 B) | WINS (-5%, +0 B) | WINS (-52%, -32 B) | WINS (-53%, -32 B) | WINS (-47%, -24 B) | WINS (+2%, +0 B) | RecordStruct +5% |
| CreatingErrorsFromArrayValueOutcome | 12.53 / 64 | WINS (-2%, +0 B) | WINS (-1%, +0 B) | WINS (-3%, +0 B) | WINS (-28%, -40 B) | WINS (-26%, -40 B) | WINS (-23%, -24 B) | WINS (-0%, +0 B) | none |
| CreatingErrorsFromArrayVoidOutcome | 7.18 / 64 | WINS (-7%, +0 B) | WINS (-14%, +0 B) | WINS (-10%, +0 B) | WINS (-45%, -32 B) | WINS (-45%, -32 B) | WINS (-39%, -24 B) | WINS (-11%, +0 B) | none |
| CreatingErrorsFromHashSetValueOutcome | 21.96 / 64 | WINS (+1%, +0 B) | WINS (+1%, +0 B) | WINS (-3%, +0 B) | WINS (-21%, -40 B) | WINS (-23%, -40 B) | WINS (-15%, -24 B) | WINS (+1%, +0 B) | none |
| CreatingErrorsFromHashSetVoidOutcome | 12.76 / 64 | WINS (-1%, +0 B) | WINS (-6%, +0 B) | WINS (-6%, +0 B) | WINS (-33%, -32 B) | WINS (-34%, -32 B) | WINS (-30%, -24 B) | WINS (-2%, +0 B) | none |
| CreatingErrorsFromImmutableArrayValueOutcome | 0.1376 / 0 | WINS (-11%, +0 B) | WINS (-12%, +0 B) | WINS (-40%, +0 B) | WINS (-99%, -40 B) | WINS (-98%, -40 B) | WINS (-98%, -24 B) | WINS (-11%, +0 B) | none |
| CreatingErrorsFromImmutableArrayVoidOutcome | 0.0094 / 0 | WINS (+236%, +0 B) | WINS (-38%, +0 B) | WINS (-7%, +0 B) | WINS (-100%, -32 B) | WINS (-100%, -32 B) | WINS (-100%, -24 B) | CONTINUE NEEDS RERUN (+1813%, +0 B) | UnionCustom +1813% |
| CreatingErrorsFromLazyValueOutcome | 35.09 / 64 | WINS (-1%, +0 B) | WINS (+0%, +0 B) | WINS (+1%, +0 B) | WINS (-19%, -40 B) | WINS (-21%, -40 B) | WINS (-15%, -24 B) | WINS (-1%, +0 B) | none |
| CreatingErrorsFromLazyVoidOutcome | 17.51 / 64 | WINS (+1%, +0 B) | CONTINUE CONFIRMED (+5%, +0 B) | CONTINUE NEEDS RERUN (+4%, +0 B) | WINS (-26%, -32 B) | WINS (-24%, -32 B) | WINS (-20%, -24 B) | WINS (+1%, +0 B) | Struct +5%, ReadonlyStruct +4% |
| CreatingErrorsFromListValueOutcome | 7.17 / 64 | WINS (-15%, +0 B) | WINS (-14%, +0 B) | WINS (-17%, +0 B) | WINS (-41%, -40 B) | WINS (-39%, -40 B) | WINS (-34%, -24 B) | WINS (-16%, +0 B) | none |
| CreatingErrorsFromListVoidOutcome | 13.02 / 64 | WINS (-8%, +0 B) | WINS (-6%, +0 B) | WINS (-6%, +0 B) | WINS (-41%, -32 B) | WINS (-41%, -32 B) | WINS (-34%, -24 B) | WINS (-10%, +0 B) | none |
| CreatingSuccessVoidOutcome | 0.6335 / 0 | WINS (+0%, +0 B) | CONTINUE NEEDS RERUN (+13670%, +0 B) | CONTINUE NEEDS RERUN (+5700%, +0 B) | WINS (-90%, -32 B) | WINS (-90%, -32 B) | CONTINUE NEEDS RERUN (+1813031%, +0 B) | CONTINUE NEEDS RERUN (+102564%, +0 B) | Union +1813031%, UnionCustom +102564%, Struct +13670%, ReadonlyStruct +5700% |
| CreatingValueOutcome | 0.3528 / 0 | CONTINUE NEEDS RERUN (+134%, +0 B) | CONTINUE NEEDS RERUN (+7%, +0 B) | CONTINUE NEEDS RERUN (+43%, +0 B) | WINS (-96%, -40 B) | WINS (-96%, -40 B) | CONTINUE NEEDS RERUN (+13175%, +0 B) | WINS (-4%, +0 B) | Union +13175%, RecordStruct +134%, ReadonlyStruct +43%, Struct +7% |
| GettingErrorsValueOutcome (ErrorsCount=1) | 0.3319 / 0 | WINS (-37%, +0 B) | WINS (-8%, +0 B) | WINS (-21%, +0 B) | WINS (-27%, +0 B) | WINS (-45%, +0 B) | WINS (-60%, +0 B) | CONTINUE NEEDS RERUN (+9%, +0 B) | UnionCustom +9% |
| GettingErrorsValueOutcome (ErrorsCount=5) | 0.3036 / 0 | WINS (-45%, +0 B) | WINS (-6%, +0 B) | WINS (-14%, +0 B) | WINS (-23%, +0 B) | WINS (-60%, +0 B) | WINS (-63%, +0 B) | WINS (-15%, +0 B) | none |
| GettingErrorsVoidOutcome (ErrorsCount=1) | 0.4692 / 0 | WINS (-13%, +0 B) | CONTINUE NEEDS RERUN (+35%, +0 B) | CONTINUE NEEDS RERUN (+50%, +0 B) | WINS (-14%, +0 B) | CONTINUE NEEDS RERUN (+15%, +0 B) | WINS (-15%, +0 B) | CONTINUE NEEDS RERUN (+46%, +0 B) | ReadonlyStruct +50%, UnionCustom +46%, Struct +35%, RecordClass +15% |
| GettingErrorsVoidOutcome (ErrorsCount=5) | 0.3221 / 0 | WINS (-41%, +0 B) | CONTINUE NEEDS RERUN (+7%, +0 B) | WINS (-11%, +0 B) | WINS (-42%, +0 B) | WINS (-27%, +0 B) | WINS (-52%, +0 B) | WINS (-10%, +0 B) | Struct +7% |
| GettingValueOutcome | 1.05 / 0 | WINS (+3%, +0 B) | CONTINUE CONFIRMED (+11%, +0 B) | WINS (-5%, +0 B) | WINS (-25%, +0 B) | WINS (-2%, +0 B) | WINS (-63%, +0 B) | CONTINUE NEEDS RERUN (+6%, +0 B) | Struct +11%, UnionCustom +6% |
| ImplicitFromArrayValueOutcome | 16.80 / 64 | CONTINUE CONFIRMED (+7%, +0 B) | CONTINUE CONFIRMED (+5%, +0 B) | CONTINUE CONFIRMED (+6%, +0 B) | WINS (-35%, -40 B) | WINS (-37%, -40 B) | WINS (-28%, -24 B) | WINS (+1%, +0 B) | RecordStruct +7%, ReadonlyStruct +6%, Struct +5% |
| ImplicitFromArrayVoidOutcome | 12.20 / 64 | WINS (+3%, +0 B) | CONTINUE CONFIRMED (+7%, +0 B) | WINS (-1%, +0 B) | WINS (-33%, -32 B) | WINS (-30%, -32 B) | WINS (-29%, -24 B) | CONTINUE CONFIRMED (+7%, +0 B) | UnionCustom +7%, Struct +7% |
| ImplicitFromErrorValueOutcome | 7.90 / 32 | WINS (-0%, +0 B) | WINS (-0%, +0 B) | WINS (-1%, +0 B) | WINS (-55%, -40 B) | WINS (-57%, -40 B) | WINS (-44%, -24 B) | WINS (+0%, +0 B) | none |
| ImplicitFromErrorVoidOutcome | 6.49 / 32 | WINS (-4%, +0 B) | CONTINUE CONFIRMED (+8%, +0 B) | WINS (+0%, +0 B) | WINS (-54%, -32 B) | WINS (-53%, -32 B) | WINS (-46%, -24 B) | CONTINUE NEEDS RERUN (+4%, +0 B) | Struct +8%, UnionCustom +4% |
| ImplicitFromListValueOutcome | 16.75 / 64 | WINS (-15%, +0 B) | WINS (-11%, +0 B) | WINS (-8%, +0 B) | WINS (-37%, -40 B) | WINS (-38%, -40 B) | WINS (-31%, -24 B) | WINS (-11%, +0 B) | none |
| ImplicitFromListVoidOutcome | 16.89 / 64 | WINS (-4%, +0 B) | WINS (+1%, +0 B) | WINS (-2%, +0 B) | WINS (-39%, -32 B) | WINS (-39%, -32 B) | WINS (-33%, -24 B) | WINS (-4%, +0 B) | none |
| ImplicitFromSpanValueOutcome | 7.95 / 64 | WINS (-1%, +0 B) | WINS (-1%, +0 B) | WINS (-6%, +0 B) | WINS (-33%, -40 B) | WINS (-31%, -40 B) | WINS (-25%, -24 B) | WINS (-2%, +0 B) | none |
| ImplicitFromSpanVoidOutcome | 12.50 / 64 | WINS (-2%, +0 B) | WINS (-5%, +0 B) | WINS (-5%, +0 B) | WINS (-36%, -32 B) | WINS (-35%, -32 B) | WINS (-34%, -24 B) | WINS (-0%, +0 B) | none |
| SwitchingValueOutcome (Success=False) | 4.31 / 0 | CONTINUE CONFIRMED (+26%, +0 B) | CONTINUE CONFIRMED (+25%, +0 B) | CONTINUE CONFIRMED (+26%, +0 B) | CONTINUE CONFIRMED (+25%, +0 B) | CONTINUE CONFIRMED (+21%, +0 B) | CONTINUE CONFIRMED (+407%, +0 B) | WINS (+0%, +0 B) | Union +407%, RecordStruct +26%, ReadonlyStruct +26%, Struct +25%, Class +25%, RecordClass +21% |
| SwitchingValueOutcome (Success=True) | 1.46 / 0 | CONTINUE CONFIRMED (+130%, +0 B) | CONTINUE CONFIRMED (+129%, +0 B) | CONTINUE CONFIRMED (+133%, +0 B) | CONTINUE CONFIRMED (+117%, +0 B) | CONTINUE CONFIRMED (+172%, +0 B) | WINS (-61%, +0 B) | CONTINUE CONFIRMED (+6%, +0 B) | RecordClass +172%, ReadonlyStruct +133%, RecordStruct +130%, Struct +129%, Class +117%, UnionCustom +6% |
| SwitchingVoidOutcome (Success=False) | 2.39 / 0 | WINS (+1%, +0 B) | WINS (+0%, +0 B) | WINS (+0%, +0 B) | WINS (-2%, +0 B) | WINS (-0%, +0 B) | CONTINUE NEEDS RERUN (+621%, +0 B) | WINS (-1%, +0 B) | Union +621% |
| SwitchingVoidOutcome (Success=True) | 3.13 / 0 | WINS (-15%, +0 B) | WINS (-16%, +0 B) | WINS (-15%, +0 B) | WINS (-11%, +0 B) | WINS (-9%, +0 B) | CONTINUE NEEDS RERUN (+1536%, +0 B) | WINS (+2%, +0 B) | Union +1536% |
| TryGettingErrorsValueOutcome (ErrorsCount=1) | 3.42 / 0 | CONTINUE CONFIRMED (+11%, +0 B) | WINS (-0%, +0 B) | CONTINUE CONFIRMED (+9%, +0 B) | CONTINUE CONFIRMED (+9%, +0 B) | WINS (-1%, +0 B) | CONTINUE NEEDS RERUN (+10423%, +0 B) | CONTINUE CONFIRMED (+10%, +0 B) | Union +10423%, RecordStruct +11%, UnionCustom +10%, Class +9%, ReadonlyStruct +9% |
| TryGettingErrorsValueOutcome (ErrorsCount=5) | 3.44 / 0 | CONTINUE CONFIRMED (+10%, +0 B) | WINS (-0%, +0 B) | CONTINUE CONFIRMED (+10%, +0 B) | CONTINUE CONFIRMED (+10%, +0 B) | WINS (-0%, +0 B) | CONTINUE NEEDS RERUN (+25851%, +0 B) | CONTINUE CONFIRMED (+10%, +0 B) | Union +25851%, UnionCustom +10%, RecordStruct +10%, ReadonlyStruct +10%, Class +10% |
| TryGettingErrorsVoidOutcome (ErrorsCount=1) | 3.44 / 0 | CONTINUE CONFIRMED (+24%, +0 B) | WINS (-0%, +0 B) | CONTINUE CONFIRMED (+10%, +0 B) | CONTINUE CONFIRMED (+10%, +0 B) | WINS (+0%, +0 B) | CONTINUE CONFIRMED (+997%, +0 B) | WINS (+0%, +0 B) | Union +997%, RecordStruct +24%, Class +10%, ReadonlyStruct +10% |
| TryGettingErrorsVoidOutcome (ErrorsCount=5) | 3.44 / 0 | CONTINUE CONFIRMED (+22%, +0 B) | WINS (+0%, +0 B) | CONTINUE CONFIRMED (+10%, +0 B) | CONTINUE CONFIRMED (+20%, +0 B) | WINS (+0%, +0 B) | CONTINUE CONFIRMED (+1001%, +0 B) | WINS (+0%, +0 B) | Union +1001%, RecordStruct +22%, Class +20%, ReadonlyStruct +10% |
| TryGettingValueOutcome | 0.5447 / 0 | CONTINUE NEEDS RERUN (+12%, +0 B) | CONTINUE NEEDS RERUN (+39%, +0 B) | CONTINUE NEEDS RERUN (+709%, +0 B) | CONTINUE NEEDS RERUN (+16%, +0 B) | WINS (+9%, +0 B) | CONTINUE NEEDS RERUN (+14%, +0 B) | CONTINUE NEEDS RERUN (+28%, +0 B) | ReadonlyStruct +709%, Struct +39%, UnionCustom +28%, Class +16%, Union +14%, RecordStruct +12% |

WINS: 220, CONTINUE: 88, LIMIT: 0

Rows still CONTINUE, worst first:

- CreatingSuccessVoidOutcome vs Union: +1813031% (NEEDS RERUN)
- CreatingSuccessVoidOutcome vs UnionCustom: +102564% (NEEDS RERUN)
- CheckingIsSuccessVoidOutcome Success=False vs RecordClass: +27787% (NEEDS RERUN)
- TryGettingErrorsValueOutcome ErrorsCount=5 vs Union: +25851% (NEEDS RERUN)
- CreatingSuccessVoidOutcome vs Struct: +13670% (NEEDS RERUN)
- CreatingValueOutcome vs Union: +13175% (NEEDS RERUN)
- TryGettingErrorsValueOutcome ErrorsCount=1 vs Union: +10423% (NEEDS RERUN)
- CreatingSuccessVoidOutcome vs ReadonlyStruct: +5700% (NEEDS RERUN)
- CreatingErrorsFromImmutableArrayVoidOutcome vs UnionCustom: +1813% (NEEDS RERUN)
- SwitchingVoidOutcome Success=True vs Union: +1536% (NEEDS RERUN)
- TryGettingErrorsVoidOutcome ErrorsCount=5 vs Union: +1001% (CONFIRMED)
- TryGettingErrorsVoidOutcome ErrorsCount=1 vs Union: +997% (CONFIRMED)
- TryGettingValueOutcome vs ReadonlyStruct: +709% (NEEDS RERUN)
- SwitchingVoidOutcome Success=False vs Union: +621% (NEEDS RERUN)
- CheckingIsSuccessVoidOutcome Success=False vs UnionCustom: +596% (NEEDS RERUN)
- SwitchingValueOutcome Success=False vs Union: +407% (CONFIRMED)
- CheckingIsSuccessVoidOutcome Success=False vs Class: +367% (NEEDS RERUN)
- CheckingHasValueVoidOutcome Success=True vs Union: +175% (NEEDS RERUN)
- CheckingHasValueValueOutcome Success=True vs Union: +173% (NEEDS RERUN)
- SwitchingValueOutcome Success=True vs RecordClass: +172% (CONFIRMED)
- CreatingValueOutcome vs RecordStruct: +134% (NEEDS RERUN)
- SwitchingValueOutcome Success=True vs ReadonlyStruct: +133% (CONFIRMED)
- SwitchingValueOutcome Success=True vs RecordStruct: +130% (CONFIRMED)
- SwitchingValueOutcome Success=True vs Struct: +129% (CONFIRMED)
- SwitchingValueOutcome Success=True vs Class: +117% (CONFIRMED)
