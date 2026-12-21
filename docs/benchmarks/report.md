# Benchmark report

## CI run 50646967104 (PR #5, commit cc8ac28)

Source: GitHub Actions workflow `Benchmarks Tests`, 33 classes, one run per class. Built by `.claude/skills/benchmark-union-optimizer/scripts/ci_report.py` from the `*-report-full-compressed.json` artifacts.

This run used the default BenchmarkDotNet job and default runtime settings. It is older than the workflow change that pins the job settings, so it cannot be compared with later runs.

### Environment

| Item | Value |
|---|---|
| Runner | GitHub-hosted, shared. AMD EPYC 7763, 1 CPU, 2 physical / 4 logical cores |
| OS | Linux Ubuntu 22.04.5 LTS |
| Runtime | .NET 11.0.1, RyuJIT x86-64-v3, SDK 11.0.101 |
| Harness | BenchmarkDotNet 0.15.8, in-process toolchain (net11 is not recognised) |
| Job / GC | default job, default GC (workstation, concurrent), tiered compilation and PGO on |

Notes:
- Units: Mean, Error (99.9 % CI half width) and StdDev in ns. Allocated in B per operation. Gen0 is collections per 1000 operations.
- Rows sorted by Mean, ascending. The baseline is `UnionCustom_*`. Ratio is Mean divided by the baseline Mean.
- Rows under about 0.3 ns are at the measurement floor (the JIT folds or hoists the work). They have no useful ratio.
- One run per class on a shared machine: only differences above the noise mean something.


### CheckingHasValueValueOutcomeBenchmarks (Success=False)

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| Union_HasValue | 0.1133 | 0.0102 | 0.0096 | 0.61 | 0.0000 | 0 |
| RecordStruct_HasValue | 0.1177 | 0.0110 | 0.0098 | 0.63 | 0.0000 | 0 |
| ReadonlyStruct_HasValue | 0.1303 | 0.0047 | 0.0039 | 0.70 | 0.0000 | 0 |
| Struct_HasValue | 0.1385 | 0.0067 | 0.0063 | 0.75 | 0.0000 | 0 |
| UnionCustomExtreme_HasValue | 0.1801 | 0.0117 | 0.0110 | 0.97 | 0.0000 | 0 |
| UnionCustom_HasValue (baseline) | 0.1857 | 0.0073 | 0.0068 | 1.00 | 0.0000 | 0 |
| RecordClass_HasValue | 0.2607 | 0.0079 | 0.0070 | 1.40 | 0.0000 | 0 |
| Class_HasValue | 0.2651 | 0.0055 | 0.0049 | 1.43 | 0.0000 | 0 |

### CheckingHasValueValueOutcomeBenchmarks (Success=True)

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| Union_HasValue | 0.0680 | 0.0078 | 0.0073 | 0.37 | 0.0000 | 0 |
| RecordStruct_HasValue | 0.1302 | 0.0047 | 0.0039 | 0.71 | 0.0000 | 0 |
| ReadonlyStruct_HasValue | 0.1319 | 0.0039 | 0.0032 | 0.71 | 0.0000 | 0 |
| Struct_HasValue | 0.1381 | 0.0108 | 0.0101 | 0.75 | 0.0000 | 0 |
| UnionCustom_HasValue (baseline) | 0.1844 | 0.0134 | 0.0126 | 1.00 | 0.0000 | 0 |
| UnionCustomExtreme_HasValue | 0.1858 | 0.0169 | 0.0159 | 1.01 | 0.0000 | 0 |
| Class_HasValue | 0.2562 | 0.0052 | 0.0046 | 1.39 | 0.0000 | 0 |
| RecordClass_HasValue | 0.2573 | 0.0065 | 0.0058 | 1.40 | 0.0000 | 0 |

### CheckingHasValueVoidOutcomeBenchmarks (Success=False)

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| RecordStruct_HasValue | 0.1185 | 0.0088 | 0.0082 | 0.82 | 0.0000 | 0 |
| ReadonlyStruct_HasValue | 0.1402 | 0.0039 | 0.0034 | 0.97 | 0.0000 | 0 |
| UnionCustom_HasValue (baseline) | 0.1439 | 0.0044 | 0.0037 | 1.00 | 0.0000 | 0 |
| Struct_HasValue | 0.1454 | 0.0052 | 0.0046 | 1.01 | 0.0000 | 0 |
| UnionCustomExtreme_HasValue | 0.1627 | 0.0028 | 0.0025 | 1.13 | 0.0000 | 0 |
| Class_HasValue | 0.2258 | 0.0071 | 0.0066 | 1.57 | 0.0000 | 0 |
| RecordClass_HasValue | 0.2693 | 0.0060 | 0.0053 | 1.87 | 0.0000 | 0 |
| Union_HasValue | 17.16 | 0.2169 | 0.2028 | 119.28 | 0.0000 | 0 |

### CheckingHasValueVoidOutcomeBenchmarks (Success=True)

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| Union_HasValue | 0.0680 | 0.0070 | 0.0065 | 0.49 | 0.0000 | 0 |
| UnionCustom_HasValue (baseline) | 0.1387 | 0.0071 | 0.0066 | 1.00 | 0.0000 | 0 |
| RecordStruct_HasValue | 0.1427 | 0.0032 | 0.0025 | 1.03 | 0.0000 | 0 |
| ReadonlyStruct_HasValue | 0.1464 | 0.0092 | 0.0086 | 1.06 | 0.0000 | 0 |
| Struct_HasValue | 0.1630 | 0.0054 | 0.0045 | 1.18 | 0.0000 | 0 |
| UnionCustomExtreme_HasValue | 0.1871 | 0.0041 | 0.0032 | 1.35 | 0.0000 | 0 |
| RecordClass_HasValue | 0.2680 | 0.0079 | 0.0074 | 1.93 | 0.0000 | 0 |
| Class_HasValue | 0.2684 | 0.0062 | 0.0058 | 1.94 | 0.0000 | 0 |

### CheckingIsSuccessValueOutcomeBenchmarks (Success=False)

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| RecordStruct_IsSuccess | 0.0993 | 0.0065 | 0.0054 | 0.68 | 0.0000 | 0 |
| ReadonlyStruct_IsSuccess | 0.1392 | 0.0044 | 0.0041 | 0.96 | 0.0000 | 0 |
| UnionCustomExtreme_IsSuccess | 0.1393 | 0.0025 | 0.0021 | 0.96 | 0.0000 | 0 |
| UnionCustom_IsSuccess (baseline) | 0.1455 | 0.0056 | 0.0052 | 1.00 | 0.0000 | 0 |
| Struct_IsSuccess | 0.1485 | 0.0064 | 0.0057 | 1.02 | 0.0000 | 0 |
| RecordClass_IsSuccess | 0.2656 | 0.0017 | 0.0015 | 1.82 | 0.0000 | 0 |
| Class_IsSuccess | 0.2952 | 0.0036 | 0.0034 | 2.03 | 0.0000 | 0 |
| Union_IsSuccess | 1.42 | 0.0177 | 0.0166 | 9.74 | 0.0000 | 0 |

### CheckingIsSuccessValueOutcomeBenchmarks (Success=True)

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| RecordStruct_IsSuccess | 0.1339 | 0.0049 | 0.0041 | 0.97 | 0.0000 | 0 |
| UnionCustom_IsSuccess (baseline) | 0.1373 | 0.0054 | 0.0045 | 1.00 | 0.0000 | 0 |
| ReadonlyStruct_IsSuccess | 0.1424 | 0.0039 | 0.0035 | 1.04 | 0.0000 | 0 |
| UnionCustomExtreme_IsSuccess | 0.1450 | 0.0072 | 0.0060 | 1.06 | 0.0000 | 0 |
| Struct_IsSuccess | 0.1477 | 0.0059 | 0.0053 | 1.08 | 0.0000 | 0 |
| Class_IsSuccess | 0.2201 | 0.0041 | 0.0035 | 1.60 | 0.0000 | 0 |
| RecordClass_IsSuccess | 0.2817 | 0.0098 | 0.0092 | 2.05 | 0.0000 | 0 |
| Union_IsSuccess | 1.74 | 0.0130 | 0.0121 | 12.67 | 0.0000 | 0 |

### CheckingIsSuccessVoidOutcomeBenchmarks (Success=False)

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| RecordClass_IsSuccess | 0.0001 | 0.0003 | 0.0003 | 0.02 | 0.0000 | 0 |
| UnionCustom_IsSuccess (baseline) | 0.0028 | 0.0028 | 0.0025 | 1.00 | 0.0000 | 0 |
| Class_IsSuccess | 0.0042 | 0.0097 | 0.0081 | 1.49 | 0.0000 | 0 |
| RecordStruct_IsSuccess | 0.0087 | 0.0113 | 0.0106 | 3.07 | 0.0000 | 0 |
| Struct_IsSuccess | 0.0140 | 0.0186 | 0.0174 | 4.94 | 0.0000 | 0 |
| ReadonlyStruct_IsSuccess | 0.0152 | 0.0137 | 0.0122 | 5.36 | 0.0000 | 0 |
| Union_IsSuccess | 0.0168 | 0.0086 | 0.0076 | 5.92 | 0.0000 | 0 |
| UnionCustomExtreme_IsSuccess | 0.0197 | 0.0064 | 0.0053 | 6.96 | 0.0000 | 0 |

### CheckingIsSuccessVoidOutcomeBenchmarks (Success=True)

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| Struct_IsSuccess | 0.0000 | 0.0000 | 0.0000 | nan | 0.0000 | 0 |
| Union_IsSuccess | 0.0000 | 0.0000 | 0.0000 | nan | 0.0000 | 0 |
| UnionCustom_IsSuccess (baseline) | 0.0000 | 0.0000 | 0.0000 | nan | 0.0000 | 0 |
| UnionCustomExtreme_IsSuccess | 0.0003 | 0.0009 | 0.0008 | nan | 0.0000 | 0 |
| RecordClass_IsSuccess | 0.0007 | 0.0026 | 0.0022 | nan | 0.0000 | 0 |
| Class_IsSuccess | 0.0014 | 0.0051 | 0.0055 | nan | 0.0000 | 0 |
| RecordStruct_IsSuccess | 0.0047 | 0.0077 | 0.0064 | nan | 0.0000 | 0 |
| ReadonlyStruct_IsSuccess | 0.0049 | 0.0072 | 0.0067 | nan | 0.0000 | 0 |

### CreatingErrorValueOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| UnionCustomExtreme_CreateError | 6.86 | 0.1764 | 0.1732 | 0.97 | 0.0004 | 32 |
| UnionCustom_CreateError (baseline) | 7.06 | 0.1765 | 0.2101 | 1.00 | 0.0004 | 32 |
| ReadonlyStruct_CreateError | 7.17 | 0.1551 | 0.1451 | 1.02 | 0.0004 | 32 |
| RecordStruct_CreateError | 7.35 | 0.1795 | 0.2740 | 1.04 | 0.0004 | 32 |
| Struct_CreateError | 7.62 | 0.1914 | 0.4437 | 1.08 | 0.0004 | 32 |
| Union_CreateError | 10.93 | 0.1122 | 0.1049 | 1.55 | 0.0007 | 56 |
| Class_CreateError | 13.46 | 0.1218 | 0.0951 | 1.91 | 0.0008 | 72 |
| RecordClass_CreateError | 13.47 | 0.3094 | 0.2743 | 1.91 | 0.0008 | 72 |

### CreatingErrorVoidOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| RecordStruct_CreateError | 5.51 | 0.0642 | 0.0569 | 0.98 | 0.0019 | 32 |
| Struct_CreateError | 5.65 | 0.0403 | 0.0357 | 1.00 | 0.0019 | 32 |
| UnionCustom_CreateError (baseline) | 5.65 | 0.0840 | 0.0786 | 1.00 | 0.0019 | 32 |
| UnionCustomExtreme_CreateError | 5.77 | 0.1440 | 0.1347 | 1.02 | 0.0019 | 32 |
| ReadonlyStruct_CreateError | 6.08 | 0.1502 | 0.1405 | 1.08 | 0.0019 | 32 |
| Union_CreateError | 10.81 | 0.0549 | 0.0486 | 1.91 | 0.0033 | 56 |
| Class_CreateError | 11.90 | 0.2025 | 0.1795 | 2.11 | 0.0038 | 64 |
| RecordClass_CreateError | 12.31 | 0.2558 | 0.2393 | 2.18 | 0.0038 | 64 |

### CreatingErrorsFromArrayValueOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| UnionCustomExtreme_CreateErrors | 12.53 | 0.0944 | 0.0883 | 1.00 | 0.0038 | 64 |
| UnionCustom_CreateErrors (baseline) | 12.55 | 0.1497 | 0.1400 | 1.00 | 0.0038 | 64 |
| Struct_CreateErrors | 12.66 | 0.2182 | 0.2041 | 1.01 | 0.0038 | 64 |
| RecordStruct_CreateErrors | 12.78 | 0.1569 | 0.1391 | 1.02 | 0.0038 | 64 |
| ReadonlyStruct_CreateErrors | 12.86 | 0.1752 | 0.1639 | 1.02 | 0.0038 | 64 |
| Union_CreateErrors | 16.33 | 0.1023 | 0.0907 | 1.30 | 0.0052 | 88 |
| RecordClass_CreateErrors | 16.95 | 0.3151 | 0.2947 | 1.35 | 0.0062 | 104 |
| Class_CreateErrors | 17.50 | 0.2677 | 0.2504 | 1.39 | 0.0062 | 104 |

### CreatingErrorsFromArrayVoidOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| UnionCustomExtreme_CreateErrors | 7.18 | 0.1634 | 0.1945 | 0.89 | 0.0038 | 64 |
| RecordStruct_CreateErrors | 7.73 | 0.1062 | 0.0993 | 0.95 | 0.0038 | 64 |
| ReadonlyStruct_CreateErrors | 7.93 | 0.1425 | 0.1264 | 0.98 | 0.0038 | 64 |
| UnionCustom_CreateErrors (baseline) | 8.10 | 0.1344 | 0.1191 | 1.00 | 0.0038 | 64 |
| Struct_CreateErrors | 8.35 | 0.1873 | 0.2916 | 1.03 | 0.0038 | 64 |
| Union_CreateErrors | 11.78 | 0.2582 | 0.2763 | 1.45 | 0.0053 | 88 |
| RecordClass_CreateErrors | 13.11 | 0.2939 | 0.3145 | 1.62 | 0.0057 | 96 |
| Class_CreateErrors | 13.13 | 0.2960 | 0.2907 | 1.62 | 0.0057 | 96 |

### CreatingErrorsFromHashSetValueOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| UnionCustom_CreateErrors (baseline) | 21.65 | 0.2455 | 0.2050 | 1.00 | 0.0038 | 64 |
| Struct_CreateErrors | 21.71 | 0.2686 | 0.2513 | 1.00 | 0.0038 | 64 |
| RecordStruct_CreateErrors | 21.74 | 0.4523 | 0.5028 | 1.00 | 0.0038 | 64 |
| UnionCustomExtreme_CreateErrors | 21.96 | 0.3202 | 0.2838 | 1.01 | 0.0038 | 64 |
| ReadonlyStruct_CreateErrors | 22.63 | 0.3597 | 0.3364 | 1.05 | 0.0038 | 64 |
| Union_CreateErrors | 25.81 | 0.3299 | 0.3086 | 1.19 | 0.0052 | 88 |
| Class_CreateErrors | 27.96 | 0.6094 | 0.7018 | 1.29 | 0.0062 | 104 |
| RecordClass_CreateErrors | 28.56 | 0.2648 | 0.2477 | 1.32 | 0.0062 | 104 |

### CreatingErrorsFromHashSetVoidOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| UnionCustomExtreme_CreateErrors | 12.76 | 0.2759 | 0.7315 | 0.98 | 0.0038 | 64 |
| RecordStruct_CreateErrors | 12.94 | 0.2781 | 0.4330 | 1.00 | 0.0038 | 64 |
| UnionCustom_CreateErrors (baseline) | 12.98 | 0.2736 | 0.3653 | 1.00 | 0.0038 | 64 |
| Struct_CreateErrors | 13.52 | 0.2892 | 0.3551 | 1.04 | 0.0038 | 64 |
| ReadonlyStruct_CreateErrors | 13.59 | 0.2015 | 0.1885 | 1.05 | 0.0038 | 64 |
| Union_CreateErrors | 18.35 | 0.3883 | 0.4315 | 1.41 | 0.0052 | 88 |
| Class_CreateErrors | 19.15 | 0.2345 | 0.2194 | 1.48 | 0.0057 | 96 |
| RecordClass_CreateErrors | 19.44 | 0.4243 | 0.4716 | 1.50 | 0.0057 | 96 |

### CreatingErrorsFromImmutableArrayValueOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| UnionCustomExtreme_CreateErrors | 0.1376 | 0.0154 | 0.0144 | 0.89 | 0.0000 | 0 |
| UnionCustom_CreateErrors (baseline) | 0.1546 | 0.0118 | 0.0110 | 1.00 | 0.0000 | 0 |
| RecordStruct_CreateErrors | 0.1553 | 0.0145 | 0.0135 | 1.00 | 0.0000 | 0 |
| Struct_CreateErrors | 0.1557 | 0.0055 | 0.0052 | 1.01 | 0.0000 | 0 |
| ReadonlyStruct_CreateErrors | 0.2276 | 0.0042 | 0.0039 | 1.47 | 0.0000 | 0 |
| Union_CreateErrors | 5.76 | 0.0443 | 0.0415 | 37.27 | 0.0014 | 24 |
| RecordClass_CreateErrors | 8.04 | 0.1381 | 0.1292 | 52.01 | 0.0024 | 40 |
| Class_CreateErrors | 9.62 | 0.2569 | 0.6539 | 62.20 | 0.0024 | 40 |

### CreatingErrorsFromImmutableArrayVoidOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| UnionCustom_CreateErrors (baseline) | 0.0005 | 0.0011 | 0.0008 | 1.00 | 0.0000 | 0 |
| RecordStruct_CreateErrors | 0.0028 | 0.0054 | 0.0060 | 5.69 | 0.0000 | 0 |
| UnionCustomExtreme_CreateErrors | 0.0094 | 0.0067 | 0.0056 | 19.13 | 0.0000 | 0 |
| ReadonlyStruct_CreateErrors | 0.0101 | 0.0188 | 0.0157 | 20.57 | 0.0000 | 0 |
| Struct_CreateErrors | 0.0150 | 0.0153 | 0.0128 | 30.66 | 0.0000 | 0 |
| Union_CreateErrors | 3.76 | 0.0313 | 0.0293 | 7690.19 | 0.0014 | 24 |
| RecordClass_CreateErrors | 4.80 | 0.1073 | 0.0896 | 9821.18 | 0.0019 | 32 |
| Class_CreateErrors | 4.88 | 0.1379 | 0.3608 | 9980.09 | 0.0019 | 32 |

### CreatingErrorsFromLazyValueOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| ReadonlyStruct_CreateErrors | 34.89 | 0.1773 | 0.1658 | 0.98 | 0.0025 | 64 |
| Struct_CreateErrors | 34.96 | 0.2387 | 0.2233 | 0.98 | 0.0025 | 64 |
| UnionCustomExtreme_CreateErrors | 35.09 | 0.2098 | 0.1963 | 0.99 | 0.0025 | 64 |
| RecordStruct_CreateErrors | 35.29 | 0.2008 | 0.1878 | 0.99 | 0.0025 | 64 |
| UnionCustom_CreateErrors (baseline) | 35.56 | 0.1649 | 0.1543 | 1.00 | 0.0025 | 64 |
| Union_CreateErrors | 41.08 | 0.1659 | 0.1552 | 1.16 | 0.0035 | 88 |
| Class_CreateErrors | 43.40 | 0.3206 | 0.2999 | 1.22 | 0.0041 | 104 |
| RecordClass_CreateErrors | 44.31 | 0.3618 | 0.3207 | 1.25 | 0.0041 | 104 |

### CreatingErrorsFromLazyVoidOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| Struct_CreateErrors | 16.63 | 0.3246 | 0.2877 | 0.96 | 0.0038 | 64 |
| ReadonlyStruct_CreateErrors | 16.85 | 0.3594 | 0.3994 | 0.97 | 0.0038 | 64 |
| UnionCustom_CreateErrors (baseline) | 17.31 | 0.3684 | 0.3941 | 1.00 | 0.0038 | 64 |
| RecordStruct_CreateErrors | 17.41 | 0.3565 | 0.3661 | 1.01 | 0.0038 | 64 |
| UnionCustomExtreme_CreateErrors | 17.51 | 0.2285 | 0.2026 | 1.01 | 0.0038 | 64 |
| Union_CreateErrors | 21.91 | 0.4560 | 0.4879 | 1.27 | 0.0052 | 88 |
| RecordClass_CreateErrors | 23.11 | 0.4901 | 0.4813 | 1.34 | 0.0057 | 96 |
| Class_CreateErrors | 23.78 | 0.4668 | 0.4138 | 1.37 | 0.0057 | 96 |

### CreatingErrorsFromListValueOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| UnionCustomExtreme_CreateErrors | 7.17 | 0.1190 | 0.0994 | 0.84 | 0.0038 | 64 |
| Struct_CreateErrors | 8.36 | 0.0793 | 0.0662 | 0.98 | 0.0038 | 64 |
| RecordStruct_CreateErrors | 8.40 | 0.1273 | 0.1128 | 0.98 | 0.0038 | 64 |
| UnionCustom_CreateErrors (baseline) | 8.54 | 0.1288 | 0.1142 | 1.00 | 0.0038 | 64 |
| ReadonlyStruct_CreateErrors | 8.60 | 0.1917 | 0.2051 | 1.01 | 0.0038 | 64 |
| Union_CreateErrors | 10.85 | 0.1758 | 0.1559 | 1.27 | 0.0053 | 88 |
| RecordClass_CreateErrors | 11.76 | 0.1617 | 0.1350 | 1.38 | 0.0062 | 104 |
| Class_CreateErrors | 12.22 | 0.2536 | 0.2372 | 1.43 | 0.0062 | 104 |

### CreatingErrorsFromListVoidOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| UnionCustomExtreme_CreateErrors | 13.02 | 0.2158 | 0.2019 | 0.90 | 0.0038 | 64 |
| ReadonlyStruct_CreateErrors | 13.83 | 0.2137 | 0.1785 | 0.95 | 0.0038 | 64 |
| Struct_CreateErrors | 13.85 | 0.2519 | 0.2357 | 0.95 | 0.0038 | 64 |
| RecordStruct_CreateErrors | 14.07 | 0.3061 | 0.4191 | 0.97 | 0.0038 | 64 |
| UnionCustom_CreateErrors (baseline) | 14.50 | 0.1837 | 0.1719 | 1.00 | 0.0038 | 64 |
| Union_CreateErrors | 19.67 | 0.2083 | 0.1948 | 1.36 | 0.0052 | 88 |
| Class_CreateErrors | 22.12 | 0.3911 | 0.3658 | 1.52 | 0.0057 | 96 |
| RecordClass_CreateErrors | 22.25 | 0.3497 | 0.3271 | 1.53 | 0.0057 | 96 |

### CreatingSuccessVoidOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| RecordStruct_CreateSuccess | 0.0000 | 0.0000 | 0.0000 | 0.00 | 0.0000 | 0 |
| Union_CreateSuccess | 0.0000 | 0.0002 | 0.0001 | 0.06 | 0.0000 | 0 |
| UnionCustom_CreateSuccess (baseline) | 0.0006 | 0.0010 | 0.0009 | 1.00 | 0.0000 | 0 |
| Struct_CreateSuccess | 0.0046 | 0.0056 | 0.0053 | 7.46 | 0.0000 | 0 |
| ReadonlyStruct_CreateSuccess | 0.0109 | 0.0041 | 0.0038 | 17.70 | 0.0000 | 0 |
| UnionCustomExtreme_CreateSuccess | 0.6335 | 0.0146 | 0.0137 | 1026.64 | 0.0000 | 0 |
| Class_CreateSuccess | 6.39 | 0.0923 | 0.0863 | 10353.96 | 0.0019 | 32 |
| RecordClass_CreateSuccess | 6.66 | 0.0795 | 0.0743 | 10791.24 | 0.0019 | 32 |

### CreatingValueOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| Union_CreateSuccess | 0.0027 | 0.0038 | 0.0034 | 0.01 | 0.0000 | 0 |
| RecordStruct_CreateSuccess | 0.1508 | 0.0127 | 0.0112 | 0.41 | 0.0000 | 0 |
| ReadonlyStruct_CreateSuccess | 0.2474 | 0.0096 | 0.0090 | 0.68 | 0.0000 | 0 |
| Struct_CreateSuccess | 0.3308 | 0.0034 | 0.0032 | 0.90 | 0.0000 | 0 |
| UnionCustomExtreme_CreateSuccess | 0.3528 | 0.0172 | 0.0134 | 0.96 | 0.0000 | 0 |
| UnionCustom_CreateSuccess (baseline) | 0.3660 | 0.0127 | 0.0119 | 1.00 | 0.0000 | 0 |
| RecordClass_CreateSuccess | 9.07 | 0.1542 | 0.1443 | 24.78 | 0.0024 | 40 |
| Class_CreateSuccess | 9.07 | 0.1398 | 0.1239 | 24.78 | 0.0024 | 40 |

### GettingErrorsValueOutcomeBenchmarks (ErrorsCount=1)

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| UnionCustom_Errors (baseline) | 0.3050 | 0.0037 | 0.0035 | 1.00 | 0.0000 | 0 |
| UnionCustomExtreme_Errors | 0.3319 | 0.0078 | 0.0069 | 1.09 | 0.0000 | 0 |
| Struct_Errors | 0.3591 | 0.0066 | 0.0061 | 1.18 | 0.0000 | 0 |
| ReadonlyStruct_Errors | 0.4208 | 0.0065 | 0.0058 | 1.38 | 0.0000 | 0 |
| Class_Errors | 0.4520 | 0.0104 | 0.0092 | 1.48 | 0.0000 | 0 |
| RecordStruct_Errors | 0.5296 | 0.0026 | 0.0023 | 1.74 | 0.0000 | 0 |
| RecordClass_Errors | 0.6009 | 0.0017 | 0.0014 | 1.97 | 0.0000 | 0 |
| Union_Errors | 0.8268 | 0.0127 | 0.0113 | 2.71 | 0.0000 | 0 |

### GettingErrorsValueOutcomeBenchmarks (ErrorsCount=5)

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| UnionCustomExtreme_Errors | 0.3036 | 0.0033 | 0.0028 | 0.85 | 0.0000 | 0 |
| Struct_Errors | 0.3245 | 0.0051 | 0.0048 | 0.90 | 0.0000 | 0 |
| ReadonlyStruct_Errors | 0.3524 | 0.0058 | 0.0052 | 0.98 | 0.0000 | 0 |
| UnionCustom_Errors (baseline) | 0.3590 | 0.0058 | 0.0054 | 1.00 | 0.0000 | 0 |
| Class_Errors | 0.3968 | 0.0050 | 0.0042 | 1.11 | 0.0000 | 0 |
| RecordStruct_Errors | 0.5475 | 0.0022 | 0.0018 | 1.53 | 0.0000 | 0 |
| RecordClass_Errors | 0.7622 | 0.0044 | 0.0037 | 2.12 | 0.0000 | 0 |
| Union_Errors | 0.8221 | 0.0031 | 0.0024 | 2.29 | 0.0000 | 0 |

### GettingErrorsVoidOutcomeBenchmarks (ErrorsCount=1)

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| ReadonlyStruct_Errors | 0.3129 | 0.0035 | 0.0031 | 0.98 | 0.0000 | 0 |
| UnionCustom_Errors (baseline) | 0.3204 | 0.0043 | 0.0036 | 1.00 | 0.0000 | 0 |
| Struct_Errors | 0.3488 | 0.0162 | 0.0143 | 1.09 | 0.0000 | 0 |
| RecordClass_Errors | 0.4087 | 0.0068 | 0.0057 | 1.28 | 0.0000 | 0 |
| UnionCustomExtreme_Errors | 0.4692 | 0.0028 | 0.0025 | 1.46 | 0.0000 | 0 |
| RecordStruct_Errors | 0.5409 | 0.0140 | 0.0124 | 1.69 | 0.0000 | 0 |
| Class_Errors | 0.5478 | 0.0037 | 0.0033 | 1.71 | 0.0000 | 0 |
| Union_Errors | 0.5532 | 0.0025 | 0.0019 | 1.73 | 0.0000 | 0 |

### GettingErrorsVoidOutcomeBenchmarks (ErrorsCount=5)

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| Struct_Errors | 0.3002 | 0.0015 | 0.0012 | 0.84 | 0.0000 | 0 |
| UnionCustomExtreme_Errors | 0.3221 | 0.0066 | 0.0062 | 0.90 | 0.0000 | 0 |
| UnionCustom_Errors (baseline) | 0.3589 | 0.0062 | 0.0055 | 1.00 | 0.0000 | 0 |
| ReadonlyStruct_Errors | 0.3619 | 0.0030 | 0.0027 | 1.01 | 0.0000 | 0 |
| RecordClass_Errors | 0.4400 | 0.0032 | 0.0028 | 1.23 | 0.0000 | 0 |
| RecordStruct_Errors | 0.5481 | 0.0035 | 0.0031 | 1.53 | 0.0000 | 0 |
| Class_Errors | 0.5551 | 0.0112 | 0.0105 | 1.55 | 0.0000 | 0 |
| Union_Errors | 0.6729 | 0.0103 | 0.0096 | 1.87 | 0.0000 | 0 |

### GettingValueOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| Struct_GetValue | 0.9437 | 0.0392 | 0.0367 | 0.96 | 0.0000 | 0 |
| UnionCustom_GetValue (baseline) | 0.9864 | 0.0558 | 0.0522 | 1.00 | 0.0000 | 0 |
| RecordStruct_GetValue | 1.02 | 0.0414 | 0.0387 | 1.03 | 0.0000 | 0 |
| UnionCustomExtreme_GetValue | 1.05 | 0.0442 | 0.0414 | 1.06 | 0.0000 | 0 |
| RecordClass_GetValue | 1.07 | 0.0365 | 0.0342 | 1.09 | 0.0000 | 0 |
| ReadonlyStruct_GetValue | 1.10 | 0.0425 | 0.0398 | 1.12 | 0.0000 | 0 |
| Class_GetValue | 1.39 | 0.0328 | 0.0307 | 1.41 | 0.0000 | 0 |
| Union_GetValue | 2.83 | 0.0334 | 0.0313 | 2.87 | 0.0000 | 0 |

### ImplicitFromArrayValueOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| RecordStruct_CreateErrors | 15.73 | 0.0671 | 0.0628 | 0.95 | 0.0007 | 64 |
| ReadonlyStruct_CreateErrors | 15.87 | 0.1067 | 0.0891 | 0.96 | 0.0007 | 64 |
| Struct_CreateErrors | 15.95 | 0.1425 | 0.1263 | 0.96 | 0.0007 | 64 |
| UnionCustom_CreateErrors (baseline) | 16.58 | 0.1013 | 0.0898 | 1.00 | 0.0007 | 64 |
| UnionCustomExtreme_CreateErrors | 16.80 | 0.1413 | 0.1253 | 1.01 | 0.0007 | 64 |
| Union_CreateErrors | 23.36 | 0.2853 | 0.2382 | 1.41 | 0.0010 | 88 |
| Class_CreateErrors | 25.71 | 0.1015 | 0.0848 | 1.55 | 0.0012 | 104 |
| RecordClass_CreateErrors | 26.61 | 0.2769 | 0.2454 | 1.61 | 0.0012 | 104 |

### ImplicitFromArrayVoidOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| UnionCustom_CreateErrors (baseline) | 11.39 | 0.2354 | 0.2202 | 1.00 | 0.0038 | 64 |
| Struct_CreateErrors | 11.39 | 0.1343 | 0.1191 | 1.00 | 0.0038 | 64 |
| RecordStruct_CreateErrors | 11.89 | 0.1453 | 0.1359 | 1.04 | 0.0038 | 64 |
| UnionCustomExtreme_CreateErrors | 12.20 | 0.1958 | 0.1736 | 1.07 | 0.0038 | 64 |
| ReadonlyStruct_CreateErrors | 12.33 | 0.1345 | 0.1192 | 1.08 | 0.0038 | 64 |
| Union_CreateErrors | 17.15 | 0.3702 | 0.3801 | 1.51 | 0.0052 | 88 |
| RecordClass_CreateErrors | 17.53 | 0.2218 | 0.1852 | 1.54 | 0.0057 | 96 |
| Class_CreateErrors | 18.26 | 0.2694 | 0.2520 | 1.60 | 0.0057 | 96 |

### ImplicitFromErrorValueOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| UnionCustom_CreateErrors (baseline) | 7.87 | 0.0404 | 0.0378 | 1.00 | 0.0004 | 32 |
| UnionCustomExtreme_CreateErrors | 7.90 | 0.0318 | 0.0282 | 1.00 | 0.0004 | 32 |
| RecordStruct_CreateErrors | 7.92 | 0.0200 | 0.0187 | 1.01 | 0.0004 | 32 |
| Struct_CreateErrors | 7.94 | 0.0383 | 0.0358 | 1.01 | 0.0004 | 32 |
| ReadonlyStruct_CreateErrors | 8.01 | 0.0462 | 0.0432 | 1.02 | 0.0004 | 32 |
| Union_CreateErrors | 14.02 | 0.0738 | 0.0691 | 1.78 | 0.0007 | 56 |
| Class_CreateErrors | 17.47 | 0.1606 | 0.1502 | 2.22 | 0.0008 | 72 |
| RecordClass_CreateErrors | 18.39 | 0.0927 | 0.0867 | 2.34 | 0.0008 | 72 |

### ImplicitFromErrorVoidOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| Struct_CreateErrors | 6.03 | 0.1488 | 0.1654 | 0.96 | 0.0019 | 32 |
| UnionCustom_CreateErrors (baseline) | 6.25 | 0.0993 | 0.0929 | 1.00 | 0.0019 | 32 |
| ReadonlyStruct_CreateErrors | 6.47 | 0.1636 | 0.2347 | 1.04 | 0.0019 | 32 |
| UnionCustomExtreme_CreateErrors | 6.49 | 0.1311 | 0.1226 | 1.04 | 0.0019 | 32 |
| RecordStruct_CreateErrors | 6.78 | 0.0818 | 0.0765 | 1.09 | 0.0019 | 32 |
| Union_CreateErrors | 12.03 | 0.1008 | 0.0893 | 1.93 | 0.0033 | 56 |
| RecordClass_CreateErrors | 13.89 | 0.3082 | 0.3898 | 2.22 | 0.0038 | 64 |
| Class_CreateErrors | 14.13 | 0.3446 | 0.6387 | 2.26 | 0.0038 | 64 |

### ImplicitFromListValueOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| UnionCustomExtreme_CreateErrors | 16.75 | 0.3038 | 0.2842 | 0.89 | 0.0007 | 64 |
| ReadonlyStruct_CreateErrors | 18.30 | 0.1944 | 0.1723 | 0.98 | 0.0007 | 64 |
| Struct_CreateErrors | 18.73 | 0.2227 | 0.1974 | 1.00 | 0.0007 | 64 |
| UnionCustom_CreateErrors (baseline) | 18.74 | 0.1584 | 0.1481 | 1.00 | 0.0007 | 64 |
| RecordStruct_CreateErrors | 19.67 | 0.1970 | 0.1746 | 1.05 | 0.0007 | 64 |
| Union_CreateErrors | 24.34 | 0.2696 | 0.2522 | 1.30 | 0.0010 | 88 |
| Class_CreateErrors | 26.47 | 0.4813 | 0.4502 | 1.41 | 0.0012 | 104 |
| RecordClass_CreateErrors | 27.14 | 0.5470 | 0.4849 | 1.45 | 0.0012 | 104 |

### ImplicitFromListVoidOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| Struct_CreateErrors | 16.72 | 0.1124 | 0.0996 | 0.95 | 0.0007 | 64 |
| UnionCustomExtreme_CreateErrors | 16.89 | 0.1395 | 0.1304 | 0.96 | 0.0007 | 64 |
| ReadonlyStruct_CreateErrors | 17.17 | 0.3132 | 0.2930 | 0.98 | 0.0007 | 64 |
| UnionCustom_CreateErrors (baseline) | 17.56 | 0.1726 | 0.1615 | 1.00 | 0.0007 | 64 |
| RecordStruct_CreateErrors | 17.56 | 0.1130 | 0.1002 | 1.00 | 0.0007 | 64 |
| Union_CreateErrors | 25.39 | 0.4219 | 0.3946 | 1.45 | 0.0010 | 88 |
| Class_CreateErrors | 27.56 | 0.1334 | 0.1248 | 1.57 | 0.0011 | 96 |
| RecordClass_CreateErrors | 27.67 | 0.4090 | 0.3826 | 1.58 | 0.0011 | 96 |

### ImplicitFromSpanValueOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| UnionCustomExtreme_CreateErrors | 7.95 | 0.0560 | 0.0496 | 0.98 | 0.0038 | 64 |
| RecordStruct_CreateErrors | 8.00 | 0.1471 | 0.1376 | 0.98 | 0.0038 | 64 |
| Struct_CreateErrors | 8.05 | 0.1233 | 0.1030 | 0.99 | 0.0038 | 64 |
| UnionCustom_CreateErrors (baseline) | 8.12 | 0.1170 | 0.1095 | 1.00 | 0.0038 | 64 |
| ReadonlyStruct_CreateErrors | 8.48 | 0.1762 | 0.2352 | 1.04 | 0.0038 | 64 |
| Union_CreateErrors | 10.58 | 0.1076 | 0.0954 | 1.30 | 0.0053 | 88 |
| RecordClass_CreateErrors | 11.59 | 0.1265 | 0.1122 | 1.43 | 0.0062 | 104 |
| Class_CreateErrors | 11.81 | 0.2402 | 0.2247 | 1.45 | 0.0062 | 104 |

### ImplicitFromSpanVoidOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| UnionCustomExtreme_CreateErrors | 12.50 | 0.2247 | 0.2101 | 1.00 | 0.0038 | 64 |
| UnionCustom_CreateErrors (baseline) | 12.54 | 0.1497 | 0.1327 | 1.00 | 0.0038 | 64 |
| RecordStruct_CreateErrors | 12.75 | 0.1919 | 0.1499 | 1.02 | 0.0038 | 64 |
| Struct_CreateErrors | 13.15 | 0.2238 | 0.1984 | 1.05 | 0.0038 | 64 |
| ReadonlyStruct_CreateErrors | 13.18 | 0.1841 | 0.1722 | 1.05 | 0.0038 | 64 |
| Union_CreateErrors | 19.07 | 0.2648 | 0.2348 | 1.52 | 0.0052 | 88 |
| RecordClass_CreateErrors | 19.29 | 0.2827 | 0.2644 | 1.54 | 0.0057 | 96 |
| Class_CreateErrors | 19.59 | 0.2649 | 0.2478 | 1.56 | 0.0057 | 96 |

### SwitchingValueOutcomeBenchmarks (Success=False)

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| Union_Switch | 0.8507 | 0.0122 | 0.0108 | 0.20 | 0.0000 | 0 |
| RecordStruct_Switch | 3.43 | 0.0449 | 0.0375 | 0.80 | 0.0000 | 0 |
| ReadonlyStruct_Switch | 3.43 | 0.0115 | 0.0096 | 0.80 | 0.0000 | 0 |
| Struct_Switch | 3.44 | 0.0254 | 0.0237 | 0.80 | 0.0000 | 0 |
| Class_Switch | 3.46 | 0.0239 | 0.0224 | 0.80 | 0.0000 | 0 |
| RecordClass_Switch | 3.56 | 0.0283 | 0.0264 | 0.83 | 0.0000 | 0 |
| UnionCustom_Switch (baseline) | 4.31 | 0.0045 | 0.0035 | 1.00 | 0.0000 | 0 |
| UnionCustomExtreme_Switch | 4.31 | 0.0247 | 0.0231 | 1.00 | 0.0000 | 0 |

### SwitchingValueOutcomeBenchmarks (Success=True)

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| RecordClass_Switch | 0.5367 | 0.0158 | 0.0148 | 0.39 | 0.0000 | 0 |
| ReadonlyStruct_Switch | 0.6257 | 0.0033 | 0.0029 | 0.46 | 0.0000 | 0 |
| RecordStruct_Switch | 0.6345 | 0.0142 | 0.0133 | 0.46 | 0.0000 | 0 |
| Struct_Switch | 0.6374 | 0.0163 | 0.0144 | 0.46 | 0.0000 | 0 |
| Class_Switch | 0.6738 | 0.0041 | 0.0035 | 0.49 | 0.0000 | 0 |
| UnionCustom_Switch (baseline) | 1.37 | 0.0127 | 0.0119 | 1.00 | 0.0000 | 0 |
| UnionCustomExtreme_Switch | 1.46 | 0.0125 | 0.0117 | 1.06 | 0.0000 | 0 |
| Union_Switch | 3.74 | 0.0067 | 0.0053 | 2.73 | 0.0000 | 0 |

### SwitchingVoidOutcomeBenchmarks (Success=False)

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| Union_Switch | 0.3307 | 0.0323 | 0.0346 | 0.14 | 0.0000 | 0 |
| RecordStruct_Switch | 2.36 | 0.0065 | 0.0055 | 0.98 | 0.0000 | 0 |
| ReadonlyStruct_Switch | 2.38 | 0.0631 | 0.0905 | 0.99 | 0.0000 | 0 |
| Struct_Switch | 2.38 | 0.0221 | 0.0206 | 0.99 | 0.0000 | 0 |
| UnionCustomExtreme_Switch | 2.39 | 0.0217 | 0.0170 | 0.99 | 0.0000 | 0 |
| RecordClass_Switch | 2.40 | 0.0052 | 0.0044 | 1.00 | 0.0000 | 0 |
| UnionCustom_Switch (baseline) | 2.40 | 0.0103 | 0.0080 | 1.00 | 0.0000 | 0 |
| Class_Switch | 2.44 | 0.0719 | 0.1435 | 1.02 | 0.0000 | 0 |

### SwitchingVoidOutcomeBenchmarks (Success=True)

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| Union_Switch | 0.1916 | 0.0265 | 0.0235 | 0.06 | 0.0000 | 0 |
| UnionCustom_Switch (baseline) | 3.07 | 0.0227 | 0.0190 | 1.00 | 0.0000 | 0 |
| UnionCustomExtreme_Switch | 3.13 | 0.0048 | 0.0040 | 1.02 | 0.0000 | 0 |
| RecordClass_Switch | 3.43 | 0.0164 | 0.0128 | 1.12 | 0.0000 | 0 |
| Class_Switch | 3.52 | 0.0501 | 0.0557 | 1.15 | 0.0000 | 0 |
| RecordStruct_Switch | 3.68 | 0.0758 | 0.0843 | 1.20 | 0.0000 | 0 |
| ReadonlyStruct_Switch | 3.69 | 0.1003 | 0.1269 | 1.20 | 0.0000 | 0 |
| Struct_Switch | 3.74 | 0.0931 | 0.1678 | 1.22 | 0.0000 | 0 |

### TryGettingErrorsValueOutcomeBenchmarks (ErrorsCount=1)

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| Union_TryGetErrors | 0.0325 | 0.0078 | 0.0069 | 0.01 | 0.0000 | 0 |
| RecordStruct_TryGetErrors | 3.10 | 0.0068 | 0.0057 | 0.99 | 0.0000 | 0 |
| UnionCustom_TryGetErrors (baseline) | 3.13 | 0.0172 | 0.0161 | 1.00 | 0.0000 | 0 |
| Class_TryGetErrors | 3.13 | 0.0237 | 0.0210 | 1.00 | 0.0000 | 0 |
| ReadonlyStruct_TryGetErrors | 3.13 | 0.0191 | 0.0179 | 1.00 | 0.0000 | 0 |
| UnionCustomExtreme_TryGetErrors | 3.42 | 0.0029 | 0.0026 | 1.10 | 0.0000 | 0 |
| Struct_TryGetErrors | 3.44 | 0.0208 | 0.0195 | 1.10 | 0.0000 | 0 |
| RecordClass_TryGetErrors | 3.44 | 0.0188 | 0.0176 | 1.10 | 0.0000 | 0 |

### TryGettingErrorsValueOutcomeBenchmarks (ErrorsCount=5)

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| Union_TryGetErrors | 0.0132 | 0.0063 | 0.0059 | 0.00 | 0.0000 | 0 |
| UnionCustom_TryGetErrors (baseline) | 3.12 | 0.0070 | 0.0058 | 1.00 | 0.0000 | 0 |
| RecordStruct_TryGetErrors | 3.13 | 0.0228 | 0.0213 | 1.01 | 0.0000 | 0 |
| ReadonlyStruct_TryGetErrors | 3.13 | 0.0219 | 0.0205 | 1.01 | 0.0000 | 0 |
| Class_TryGetErrors | 3.13 | 0.0234 | 0.0219 | 1.01 | 0.0000 | 0 |
| UnionCustomExtreme_TryGetErrors | 3.44 | 0.0126 | 0.0111 | 1.10 | 0.0000 | 0 |
| RecordClass_TryGetErrors | 3.45 | 0.0258 | 0.0241 | 1.11 | 0.0000 | 0 |
| Struct_TryGetErrors | 3.45 | 0.0278 | 0.0260 | 1.11 | 0.0000 | 0 |

### TryGettingErrorsVoidOutcomeBenchmarks (ErrorsCount=1)

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| Union_TryGetErrors | 0.3134 | 0.0041 | 0.0032 | 0.09 | 0.0000 | 0 |
| RecordStruct_TryGetErrors | 2.78 | 0.0049 | 0.0038 | 0.81 | 0.0000 | 0 |
| Class_TryGetErrors | 3.13 | 0.0206 | 0.0193 | 0.91 | 0.0000 | 0 |
| ReadonlyStruct_TryGetErrors | 3.13 | 0.0247 | 0.0231 | 0.91 | 0.0000 | 0 |
| UnionCustom_TryGetErrors (baseline) | 3.43 | 0.0187 | 0.0156 | 1.00 | 0.0000 | 0 |
| RecordClass_TryGetErrors | 3.44 | 0.0200 | 0.0177 | 1.00 | 0.0000 | 0 |
| UnionCustomExtreme_TryGetErrors | 3.44 | 0.0219 | 0.0205 | 1.00 | 0.0000 | 0 |
| Struct_TryGetErrors | 3.44 | 0.0206 | 0.0193 | 1.00 | 0.0000 | 0 |

### TryGettingErrorsVoidOutcomeBenchmarks (ErrorsCount=5)

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| Union_TryGetErrors | 0.3125 | 0.0017 | 0.0015 | 0.09 | 0.0000 | 0 |
| RecordStruct_TryGetErrors | 2.82 | 0.0265 | 0.0235 | 0.82 | 0.0000 | 0 |
| Class_TryGetErrors | 2.86 | 0.0027 | 0.0023 | 0.83 | 0.0000 | 0 |
| ReadonlyStruct_TryGetErrors | 3.14 | 0.0268 | 0.0251 | 0.91 | 0.0000 | 0 |
| UnionCustom_TryGetErrors (baseline) | 3.43 | 0.0193 | 0.0161 | 1.00 | 0.0000 | 0 |
| Struct_TryGetErrors | 3.44 | 0.0190 | 0.0177 | 1.00 | 0.0000 | 0 |
| RecordClass_TryGetErrors | 3.44 | 0.0210 | 0.0186 | 1.00 | 0.0000 | 0 |
| UnionCustomExtreme_TryGetErrors | 3.44 | 0.0238 | 0.0223 | 1.00 | 0.0000 | 0 |

### TryGettingValueOutcomeBenchmarks

| Method | Mean (ns) | Error (ns) | StdDev (ns) | Ratio | Gen0/1000 | Allocated (B) |
|---|---:|---:|---:|---:|---:|---:|
| ReadonlyStruct_TryGetValue | 0.0674 | 0.0179 | 0.0159 | 0.16 | 0.0000 | 0 |
| Struct_TryGetValue | 0.3921 | 0.0353 | 0.0295 | 0.92 | 0.0000 | 0 |
| UnionCustom_TryGetValue (baseline) | 0.4249 | 0.0324 | 0.0303 | 1.00 | 0.0000 | 0 |
| Class_TryGetValue | 0.4708 | 0.0124 | 0.0116 | 1.11 | 0.0000 | 0 |
| Union_TryGetValue | 0.4762 | 0.0189 | 0.0168 | 1.12 | 0.0000 | 0 |
| RecordStruct_TryGetValue | 0.4843 | 0.0361 | 0.0338 | 1.14 | 0.0000 | 0 |
| RecordClass_TryGetValue | 0.4990 | 0.0380 | 0.0337 | 1.17 | 0.0000 | 0 |
| UnionCustomExtreme_TryGetValue | 0.5447 | 0.0475 | 0.0528 | 1.28 | 0.0000 | 0 |


## 2026-12-20: plan item 1 (one state byte) measured in CI

Runs, all on branch `perf/union-extreme`, same pinned workflow settings (warmup 10, 25 iterations, core 1, tiering, PGO, ReadyToRun and server/concurrent GC off):

| Run | Commit | Meaning |
|---|---|---|
| 50658489242 | 25a2e47 | reference (before the change) |
| 50659630232 | 756e0bf | after, run 1 |
| 50665132247 | 756e0bf | after, run 2 (same commit as run 1) |

GitHub gives every job its own machine. Each run used 4 to 5 different CPU models for its 33 classes, and 6 models appeared across the three runs (EPYC 7763, 9V45, 9V74, Xeon Platinum 8370C, Xeon Platinum 8573C, Xeon 6973P-C), and the same class often got a different CPU in the next run. So a class can be compared between runs only when both ran on the same CPU model. `ci_report.py <before> compare <after>` does this.

Same-CPU pairs, reference against after run 2 (Extreme Mean in ns):

| Scenario | CPU | Before | After | Change |
|---|---|---:|---:|---:|
| CheckingHasValueValueOutcome (Success=False) | AMD EPYC 9V74 | 0.0212 | 0.0213 | +0.6 % |
| CheckingHasValueValueOutcome (Success=True) | AMD EPYC 9V74 | 0.2751 | 0.0001 | -100.0 % |
| CheckingIsSuccessVoidOutcome (Success=False) | INTEL XEON PLATINUM 8573C | 0.0230 | 0.0201 | -12.5 % |
| CheckingIsSuccessVoidOutcome (Success=True) | INTEL XEON PLATINUM 8573C | 0.0225 | 0.0068 | -69.8 % |
| CreatingErrorValueOutcome | AMD EPYC 9V74 | 7.55 | 6.93 | -8.3 % |
| CreatingErrorsFromArrayValueOutcome | AMD EPYC 7763 | 29.35 | 28.69 | -2.3 % |
| CreatingErrorsFromHashSetVoidOutcome | AMD EPYC 9V45 | 52.35 | 55.76 | +6.5 % |
| CreatingErrorsFromImmutableArrayValueOutcome | AMD EPYC 7763 | 0.3346 | 0.3389 | +1.3 % |
| CreatingErrorsFromLazyVoidOutcome | AMD EPYC 7763 | 57.97 | 59.53 | +2.7 % |
| CreatingSuccessVoidOutcome | AMD EPYC 9V74 | 0.2756 | 0.2689 | -2.4 % |
| GettingErrorsValueOutcome (ErrorsCount=1) | AMD EPYC 9V74 | 0.3367 | 0.5320 | +58.0 % |
| GettingErrorsValueOutcome (ErrorsCount=5) | AMD EPYC 9V74 | 0.3081 | 0.5471 | +77.6 % |
| GettingValueOutcome | AMD EPYC 7763 | 0.9456 | 0.9612 | +1.7 % |
| SwitchingValueOutcome (Success=False) | AMD EPYC 7763 | 4.37 | 5.03 | +15.0 % |
| SwitchingValueOutcome (Success=True) | AMD EPYC 7763 | 1.37 | 1.37 | +0.3 % |

Noise check: runs 1 and 2 are the same commit. On the same CPU they differ by about 2 % on rows above 1 ns (`CreatingErrorValue` 6.82 against 6.93 ns, `CreatingErrorsFromHashSetValue` +0.2 %, `SwitchingVoid` 4.03 against 3.97 ns, `GettingErrorsValue` 0.530 against 0.532 ns). Rows near or under 0.3 ns jump more (`CreatingValue` 0.31 against 0.04 ns), so they stay NEEDS RERUN.

Result: the change gave no gain where it was meant to (`SwitchingValue` success 1.370 against 1.375 ns), made `SwitchingValue` on error 15 % slower (4.37 against 5.03 ns) and `GettingErrorsValue` slower by 0.2 ns (reproduced in both after runs). It was reverted (commit 428cfe2).

## 2026-12-20: plan item 3 (`AggressiveInlining` on `TryGetValue`) measured in CI

| Run | Commit | Meaning |
|---|---|---|
| 50658489242 | 25a2e47 | reference |
| 50687840172 | 75e6794 | after item 3, PR run |
| 50687834782 | 75e6794 | after item 3, manual run (same commit) |

Same-CPU pair, EPYC 7763, `SwitchingVoid` (Extreme Mean): error 4.07 -> 0.95 ns (-77 %), success 4.06 -> 0.62 ns (-85 %). Few other classes landed on the same CPU in both runs, so the Extreme/Struct ratio inside one class (same machine, same run) is the main evidence:

| Scenario | Reference | After, run 1 | After, run 2 |
|---|---:|---:|---:|
| SwitchingVoid, success | 1.2x | 0.2x | 0.1x |
| SwitchingVoid, error | 1.3x | 0.3x | 0.4x |
| TryGettingErrorsValue (1 and 5 errors) | 1.0x | 0.2x | 0.3x |
| TryGettingErrorsVoid (1 and 5 errors) | 1.0x | 0.0x | 0.2x |
| SwitchingValue, error | 1.2x | 0.2x | 0.4x |
| SwitchingValue, success | 2.2x | n/a (Struct row removed by the JIT) | 1.9x |
| GettingValue, GettingErrors, Checking* | about 1.0x | about 1.0x | about 1.0x |

Reads that were not touched stay where they were (`GettingValue` about 1.0x, `CheckingIsSuccess` about 1.0x). `status.md` goes from 210 WINS / 98 CONTINUE (reference) to 231 / 77 (run 1) and 235 / 73 (run 2). The noise between two runs of one commit on one CPU is about 2 %, far below these gaps.

Caveat: this workflow runs with `TieredCompilation`, `TieredPGO` and `ReadyToRun` off. Without PGO the JIT did not inline the other variations' `TryGetValue`, so part of the gap is the benchmark setting. Plan item 17 checks it under default settings.

## 2026-12-21: plan item 17, item 3 under the default runtime settings

Runs on commit 83a2adc (same code as 75e6794 for `src/`): 50700835727 with `default_runtime=true` (tiered compilation, PGO, ReadyToRun and concurrent GC on) and 50700839441 in the pinned mode. Counts, warmup and core affinity are the same in both. Inside one class, same machine, Extreme Mean in ns and its ratio to Struct:

| Scenario | Reference (pinned, no inlining hint) | Pinned, after item 3 | Default runtime, after item 3 |
|---|---:|---:|---:|
| SwitchingVoid, error | 1.3x (4.07) | 0.3x (0.94) | 0.2x (0.54) |
| SwitchingVoid, success | 1.2x (4.06) | 0.2x (0.63) | 0.2x (0.93) |
| SwitchingValue, error | 1.2x (4.37) | 0.3x (0.93) | 0.6x (1.52) |
| TryGettingErrorsValue (1 and 5 errors) | 1.0x (2.0) | 0.1x (0.33) | 0.0x (0.00 to 0.01) |
| TryGettingErrorsVoid (1 and 5 errors) | 1.0x (4.0) | 0.2x (0.38) | 0.0x (0.00) |
| SwitchingValue, success | 2.2x (1.37) | 2.6x (0.92) | n/a (Struct row folded by the JIT) |
| GettingValue | 1.0x | 1.9x (0.70) | 0.9x (0.47) |
| GettingErrorsValue | 0.6x | n/a | 0.6x (0.4) |

The gain does not depend on the pinned settings. With tiering and PGO on, Extreme is still 0.0x to 0.6x of Struct on the error and `switch` paths, so the other variations' `TryGetValue` is slower than Extreme's even with PGO. The `SwitchingValue` error gap is smaller in default mode (0.6x against 0.3x). Rows at 0.00 ns mean the JIT folded the work; they only say "not measurable". Runs landed on different CPUs, so only the in-class ratios are used here.

## 2026-12-21: plan item 4 (throw helpers) measured in CI

Runs on commit 2906aae: 50710038942 (PR) and 50710036252 (manual), pinned settings. Compared with the three pinned runs after item 3 (50687840172, 50687834782, 50700839441). The runs landed on different CPUs, so the Extreme/Struct ratio inside each class is used.

| Scenario | After item 3 (three runs) | After item 4 (two runs) |
|---|---|---|
| GettingValue, Extreme ns | 0.56, 1.11, 0.70 | 0.84, 0.65 |
| SwitchingValue success, ratio to Struct | 1.9x, 2.6x | 2.2x |
| GettingErrorsValue, ratio to Struct | 1.0x, 1.0x | 1.2x (one run) |
| GettingErrorsVoid, Extreme ns | 0.91, 0.66, 0.69 | 0.94, 0.46 |
| SwitchingVoid, TryGetting*, ratio to Struct | 0.0x to 0.4x | 0.0x to 0.3x |

The spread between the three item 3 runs is as large as the difference to the item 4 runs, so there is no gain. The change was reverted (see `plan.md` item 4).

## 2026-12-21: plan items 2, 18 and 20 (run 50790630927, commit 8098263; run 50793955247)

Pinned settings. Baseline = the five pinned runs after item 3 (50687840172, 50687834782, 50700839441, 50710038942, 50710036252). The runs landed on different CPUs, so the Extreme/Struct ratio inside one class is used (lower is better; the baseline column shows the five values).

| Scenario | Baseline ratios | Run 50790630927 |
|---|---|---:|
| CreatingErrorsFromArrayValue | 1.85, 1.74, 1.92, 1.78, 2.00 | 0.99x (12.7 ns) |
| CreatingErrorsFromArrayVoid | 1.97, 1.91, 1.85, 2.15, 1.96 | 1.06x (15.0 ns) |
| ImplicitFromArrayValue | 1.81, 1.79, 1.71, 1.85, 1.84 | 1.01x (19.8 ns) |
| ImplicitFromArrayVoid | 2.05, 2.00, 1.80, 2.02, 1.97 | 0.98x (8.2 ns) |
| SwitchingValue, error | 0.17, 0.40, 0.26, 0.32, 0.56 | 0.43x (1.62 ns) |
| SwitchingValue, success | 1.92, 2.59, 2.24 | 2.15x (0.66 ns) |
| SwitchingVoid, error / success | 0.12 to 0.40 / 0.00 to 0.18 | 0.23x / 0.24x |
| TryGettingErrorsValue | 0.03 to 0.26 | 0.08x to 0.09x |
| TryGettingErrorsVoid | 0.00 to 0.17 | 0.09x to 0.11x |
| Controls: list, span, hash set, lazy, single error | about 0.8x to 1.05x | unchanged (0.81x to 1.06x) |

- Item 18 (`From(Error[])` with `ImmutableArray.Create`): the four array rows went from about 1.9x to 1.0x of Struct. The controls did not move, so this is the effect of the change.
- Item 2 (`TryGetValue` returns empty errors): all values are inside the spread of the baseline. No speed gain; kept for the simpler code and the same behavior as the classic variations.
- `SwitchingValue` success stays at about 2.2x (target of plan item 19).
- Run 50793955247 (`SwitchingVoid`, `TryGettingErrorsVoid`, with `jit_disasm`): see `analysis.md` and plan item 20.

## 2026-12-21: plan item 19 (state byte on top of inlined `TryGetValue`), runs 50817605779 and 50817647061

Commit 17decf4 on top of 8098263. Baseline = the runs with the old layout (b1, b2, pin, c1, c2, d1). Extreme/Struct inside one class, and Extreme ns on the same CPU where a pair exists.

| Scenario | Before | After |
|---|---|---|
| SwitchingValue success, ratio to Struct | 1.92, 2.59, 2.24, 2.15 | 1.92 |
| SwitchingValue success, same CPU (EPYC 7763), ns | 1.13 | 1.21 |
| SwitchingValue error, ratio to Struct | 0.17, 0.40, 0.26, 0.32, 0.56, 0.43 | 0.42, 0.30 |
| TryGettingValue, same CPU (EPYC 9V45), ns | 0.44, 0.50 | 0.45 |
| GettingValue, ratio to Struct | 0.78 to 1.93 | 1.13, 1.07, 1.04 |
| Creation rows (error, list, single error) | about 0.95 to 1.0 | unchanged |

No gain. The generated code loads three fields instead of four but still saves five registers and compares the byte three times. The change was reverted (commit 2ab42c5).

## 2026-12-21: plan item 10, switching over mixed successes and errors (runs 50831747047 and 50831761245, commit 0ec8e2b)

New classes `SwitchingMixedValueOutcomeBenchmarks` and `SwitchingMixedVoidOutcomeBenchmarks`: 1024 results per call, the share of successes is 50, 90 or 99 percent, a fixed seed gives every variation the same sequence. Time is per item. Two independent samples (a manual run of the two classes and the full PR run), same CPU model in both (EPYC 7763 for the value result, EPYC 9V74 for the void result).

Value result, Extreme in ns and as a ratio to Struct:

| Successes | Struct | Extreme, sample 1 | Extreme, sample 2 | Extreme / Struct | UnionCustom / Struct | Union (declared) / Struct |
|---|---:|---:|---:|---:|---:|---:|
| 50 % | 2.92 | 1.37 | 1.37 | 0.47x | 1.08x to 1.17x | 1.05x to 1.11x |
| 90 % | 1.14 | 0.80 | 0.81 | 0.70x | 1.28x to 1.32x | 2.15x to 2.16x |
| 99 % | 0.69 | 0.67 | 0.68 | 0.97x to 0.98x | 1.82x to 1.83x | 3.22x |

Void result (Extreme / Struct): 0.31x, 0.36x, 0.35x in sample 1 and 0.42x, 0.51x, 0.54x in sample 2 (Struct 3.0 to 3.8 ns, Extreme 1.2 to 1.6 ns). The declared union is 0.15x to 0.27x of Struct here (its success is a plain `default`).

Class and record variations are 0.9x to 1.5x of Struct. Allocations are 0 B in every row.
