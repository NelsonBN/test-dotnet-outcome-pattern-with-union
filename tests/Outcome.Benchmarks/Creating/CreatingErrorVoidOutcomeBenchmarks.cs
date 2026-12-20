using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace Outcome.Benchmarks.Tests;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class CreatingErrorVoidOutcomeBenchmarks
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
    public OutcomeRecordStruct.Outcome RecordStruct_CreateError() => OutcomeRecordStruct.Outcome.From(_errorRecordStruct);

    [Benchmark]
    public OutcomeStruct.Outcome Struct_CreateError() => OutcomeStruct.Outcome.From(_errorStruct);

    [Benchmark]
    public OutcomeReadonlyStruct.Outcome ReadonlyStruct_CreateError() => OutcomeReadonlyStruct.Outcome.From(_errorReadonlyStruct);

    [Benchmark]
    public OutcomeClass.Outcome Class_CreateError() => OutcomeClass.Outcome.From(_errorClass);

    [Benchmark]
    public OutcomeRecordClass.Outcome RecordClass_CreateError() => OutcomeRecordClass.Outcome.From(_errorRecordClass);

    [Benchmark]
    public OutcomeUnion.Outcome Union_CreateError() => OutcomeUnion.Outcome.From(_errorUnion);

    [Benchmark(Baseline = true)]
    public OutcomeUnionCustom.Outcome UnionCustom_CreateError() => OutcomeUnionCustom.Outcome.From(_errorUnionCustom);

    [Benchmark]
    public OutcomeUnionCustomExtreme.Outcome UnionCustomExtreme_CreateError() => OutcomeUnionCustomExtreme.Outcome.From(_errorUnionCustomExtreme);
}
