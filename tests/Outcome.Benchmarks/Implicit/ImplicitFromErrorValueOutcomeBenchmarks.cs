using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Outcome.Benchmarks.Fakes;

namespace Outcome.Benchmarks.Tests;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class ImplicitFromErrorValueOutcomeBenchmarks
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
    public OutcomeRecordStruct.Outcome<FakeModel> RecordStruct_CreateErrors() => _errorRecordStruct;

    [Benchmark]
    public OutcomeStruct.Outcome<FakeModel> Struct_CreateErrors() => _errorStruct;

    [Benchmark]
    public OutcomeReadonlyStruct.Outcome<FakeModel> ReadonlyStruct_CreateErrors() => _errorReadonlyStruct;

    [Benchmark]
    public OutcomeClass.Outcome<FakeModel> Class_CreateErrors() => _errorClass;

    [Benchmark]
    public OutcomeRecordClass.Outcome<FakeModel> RecordClass_CreateErrors() => _errorRecordClass;

    [Benchmark]
    public OutcomeUnion.Outcome<FakeModel> Union_CreateErrors() => _errorUnion;

    [Benchmark(Baseline = true)]
    public OutcomeUnionCustom.Outcome<FakeModel> UnionCustom_CreateErrors() => _errorUnionCustom;

    [Benchmark]
    public OutcomeUnionCustomExtreme.Outcome<FakeModel> UnionCustomExtreme_CreateErrors() => _errorUnionCustomExtreme;
}
