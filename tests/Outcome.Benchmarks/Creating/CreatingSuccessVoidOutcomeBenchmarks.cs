using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace Outcome.Benchmarks.Tests;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class CreatingSuccessVoidOutcomeBenchmarks
{
    [Benchmark]
    public OutcomeRecordStruct.Outcome RecordStruct_CreateSuccess() => new();

    [Benchmark]
    public OutcomeStruct.Outcome Struct_CreateSuccess() => new();

    [Benchmark]
    public OutcomeReadonlyStruct.Outcome ReadonlyStruct_CreateSuccess() => new();

    [Benchmark]
    public OutcomeClass.Outcome Class_CreateSuccess() => new();

    [Benchmark]
    public OutcomeRecordClass.Outcome RecordClass_CreateSuccess() => new();

    [Benchmark]
    public OutcomeUnion.Outcome Union_CreateSuccess() => new();

    [Benchmark(Baseline = true)]
    public OutcomeUnionCustom.Outcome UnionCustom_CreateSuccess() => new();

    [Benchmark]
    public static OutcomeUnionCustomExtreme.Outcome UnionCustomExtreme_CreateSuccess() => new();
}
