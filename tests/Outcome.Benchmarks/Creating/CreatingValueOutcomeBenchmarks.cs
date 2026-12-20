using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Outcome.Benchmarks.Fakes;

namespace Outcome.Benchmarks.Tests;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class CreatingValueOutcomeBenchmarks
{
    private FakeModel _model = null!;

    [GlobalSetup]
    public void Setup() => _model = new();

    [Benchmark]
    public OutcomeRecordStruct.Outcome<FakeModel> RecordStruct_CreateSuccess() => new(_model);

    [Benchmark]
    public OutcomeStruct.Outcome<FakeModel> Struct_CreateSuccess() => new(_model);

    [Benchmark]
    public OutcomeReadonlyStruct.Outcome<FakeModel> ReadonlyStruct_CreateSuccess() => new(_model);

    [Benchmark]
    public OutcomeClass.Outcome<FakeModel> Class_CreateSuccess() => new(_model);

    [Benchmark]
    public OutcomeRecordClass.Outcome<FakeModel> RecordClass_CreateSuccess() => new(_model);

    [Benchmark]
    public OutcomeUnion.Outcome<FakeModel> Union_CreateSuccess() => _model;

    [Benchmark(Baseline = true)]
    public OutcomeUnionCustom.Outcome<FakeModel> UnionCustom_CreateSuccess() => _model;

    [Benchmark]
    public OutcomeUnionCustomExtreme.Outcome<FakeModel> UnionCustomExtreme_CreateSuccess() => _model;
}
