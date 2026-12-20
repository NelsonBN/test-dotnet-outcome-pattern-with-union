using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace Outcome.Benchmarks.Tests;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class ImplicitFromErrorVoidOutcomeBenchmarks
{
    private OutcomeRecordStruct.Error _errorRecordStruct;
    private OutcomeStruct.Error _errorStruct;
    private OutcomeReadonlyStruct.Error _errorReadonlyStruct;
    private OutcomeClass.Error _errorClass;
    private OutcomeRecordClass.Error _errorRecordClass;
    private OutcomeUnion.Error _errorUnion;
    private OutcomeUnionCustom.Error _errorUnionCustom;
    private OutcomeUnionCustomExtreme.Error _errorUnionCustomExtreme;

    [GlobalSetup]
    public void Setup()
    {
        _errorRecordStruct = new("fake1");
        _errorStruct = new("fake1");
        _errorReadonlyStruct = new("fake1");
        _errorClass = new("fake1");
        _errorRecordClass = new("fake1");
        _errorUnion = new("fake1");
        _errorUnionCustom = new("fake1");
        _errorUnionCustomExtreme = new("fake1");
    }

    [Benchmark]
    public OutcomeRecordStruct.Outcome RecordStruct_CreateErrors() => _errorRecordStruct;

    [Benchmark]
    public OutcomeStruct.Outcome Struct_CreateErrors() => _errorStruct;

    [Benchmark]
    public OutcomeReadonlyStruct.Outcome ReadonlyStruct_CreateErrors() => _errorReadonlyStruct;

    [Benchmark]
    public OutcomeClass.Outcome Class_CreateErrors() => _errorClass;

    [Benchmark]
    public OutcomeRecordClass.Outcome RecordClass_CreateErrors() => _errorRecordClass;

    [Benchmark]
    public OutcomeUnion.Outcome Union_CreateErrors() => _errorUnion;

    [Benchmark(Baseline = true)]
    public OutcomeUnionCustom.Outcome UnionCustom_CreateErrors() => _errorUnionCustom;

    [Benchmark]
    public OutcomeUnionCustomExtreme.Outcome UnionCustomExtreme_CreateErrors() => _errorUnionCustomExtreme;
}
