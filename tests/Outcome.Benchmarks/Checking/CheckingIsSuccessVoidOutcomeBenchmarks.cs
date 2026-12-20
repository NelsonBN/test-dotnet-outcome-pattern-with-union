using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace Outcome.Benchmarks.Tests;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class CheckingIsSuccessVoidOutcomeBenchmarks
{
    private OutcomeRecordStruct.Outcome _recordStruct;
    private OutcomeStruct.Outcome _struct;
    private OutcomeReadonlyStruct.Outcome _readonlyStruct;
    private OutcomeClass.Outcome _class = null!;
    private OutcomeRecordClass.Outcome _recordClass = null!;
    private OutcomeUnion.Outcome _union;
    private OutcomeUnionCustom.Outcome _unionCustom;
    private OutcomeUnionCustomExtreme.Outcome _unionCustomExtreme;

    [Params(true, false)]
    public bool Success { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        OutcomeRecordStruct.Error errorRecordStruct = new("fake");
        OutcomeStruct.Error errorStruct = new("fake");
        OutcomeReadonlyStruct.Error errorReadonlyStruct = new("fake");
        OutcomeClass.Error errorClass = new("fake");
        OutcomeRecordClass.Error errorRecordClass = new("fake");
        OutcomeUnion.Error errorUnion = new("fake");
        OutcomeUnionCustom.Error errorUnionCustom = new("fake");
        OutcomeUnionCustomExtreme.Error errorUnionCustomExtreme = new("fake");

        _recordStruct = Success ? new() : OutcomeRecordStruct.Outcome.From(errorRecordStruct);
        _struct = Success ? new() : OutcomeStruct.Outcome.From(errorStruct);
        _readonlyStruct = Success ? new() : OutcomeReadonlyStruct.Outcome.From(errorReadonlyStruct);
        _class = Success ? new() : OutcomeClass.Outcome.From(errorClass);
        _recordClass = Success ? new() : OutcomeRecordClass.Outcome.From(errorRecordClass);
        _union = Success ? new OutcomeUnion.Outcome() : OutcomeUnion.Outcome.From(errorUnion);
        _unionCustom = Success ? new OutcomeUnionCustom.Outcome() : OutcomeUnionCustom.Outcome.From(errorUnionCustom);
        _unionCustomExtreme = Success ? new OutcomeUnionCustomExtreme.Outcome() : OutcomeUnionCustomExtreme.Outcome.From(errorUnionCustomExtreme);
    }

    [Benchmark]
    public bool RecordStruct_IsSuccess()
    {
        if(_recordStruct.IsSuccess)
        {
            return true;
        }

        return false;
    }

    [Benchmark]
    public bool Struct_IsSuccess()
    {
        if(_struct.IsSuccess)
        {
            return true;
        }

        return false;
    }

    [Benchmark]
    public bool ReadonlyStruct_IsSuccess()
    {
        if(_readonlyStruct.IsSuccess)
        {
            return true;
        }

        return false;
    }

    [Benchmark]
    public bool Class_IsSuccess()
    {
        if(_class.IsSuccess)
        {
            return true;
        }

        return false;
    }

    [Benchmark]
    public bool RecordClass_IsSuccess()
    {
        if(_recordClass.IsSuccess)
        {
            return true;
        }

        return false;
    }

    [Benchmark]
    public bool Union_IsSuccess()
    {
        if(_union.IsSuccess)
        {
            return true;
        }

        return false;
    }

    [Benchmark(Baseline = true)]
    public bool UnionCustom_IsSuccess()
    {
        if(_unionCustom.IsSuccess)
        {
            return true;
        }

        return false;
    }

    [Benchmark]
    public bool UnionCustomExtreme_IsSuccess()
    {
        if(_unionCustomExtreme.IsSuccess)
        {
            return true;
        }

        return false;
    }
}
