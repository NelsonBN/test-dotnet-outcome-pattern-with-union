using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Outcome.Benchmarks.Fakes;

namespace Outcome.Benchmarks.Tests;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class CreatingErrorValueOutcomeBenchmarks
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
        _errorRecordStruct = new("fake");
        _errorStruct = new("fake");
        _errorReadonlyStruct = new("fake");
        _errorClass = new("fake");
        _errorRecordClass = new("fake");
        _errorUnion = new("fake");
        _errorUnionCustom = new("fake");
        _errorUnionCustomExtreme = new("fake");
    }

    [Benchmark]
    public OutcomeRecordStruct.Outcome<FakeModel> RecordStruct_CreateError() => OutcomeRecordStruct.Outcome<FakeModel>.From(_errorRecordStruct);

    [Benchmark]
    public OutcomeStruct.Outcome<FakeModel> Struct_CreateError() => OutcomeStruct.Outcome<FakeModel>.From(_errorStruct);

    [Benchmark]
    public OutcomeReadonlyStruct.Outcome<FakeModel> ReadonlyStruct_CreateError() => OutcomeReadonlyStruct.Outcome<FakeModel>.From(_errorReadonlyStruct);

    [Benchmark]
    public OutcomeClass.Outcome<FakeModel> Class_CreateError() => OutcomeClass.Outcome<FakeModel>.From(_errorClass);

    [Benchmark]
    public OutcomeRecordClass.Outcome<FakeModel> RecordClass_CreateError() => OutcomeRecordClass.Outcome<FakeModel>.From(_errorRecordClass);

    [Benchmark]
    public OutcomeUnion.Outcome<FakeModel> Union_CreateError() => OutcomeUnion.Outcome<FakeModel>.From(_errorUnion);

    [Benchmark(Baseline = true)]
    public OutcomeUnionCustom.Outcome<FakeModel> UnionCustom_CreateError() => OutcomeUnionCustom.Outcome<FakeModel>.From(_errorUnionCustom);

    [Benchmark]
    public OutcomeUnionCustomExtreme.Outcome<FakeModel> UnionCustomExtreme_CreateError() => OutcomeUnionCustomExtreme.Outcome<FakeModel>.From(_errorUnionCustomExtreme);
}
