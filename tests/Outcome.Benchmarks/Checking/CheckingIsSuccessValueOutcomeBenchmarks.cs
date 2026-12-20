using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Outcome.Benchmarks.Fakes;

namespace Outcome.Benchmarks.Tests;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class CheckingIsSuccessValueOutcomeBenchmarks
{
    private OutcomeRecordStruct.Outcome<FakeModel> _recordStruct;
    private OutcomeStruct.Outcome<FakeModel> _struct;
    private OutcomeReadonlyStruct.Outcome<FakeModel> _readonlyStruct;
    private OutcomeClass.Outcome<FakeModel> _class = null!;
    private OutcomeRecordClass.Outcome<FakeModel> _recordClass = null!;
    private OutcomeUnion.Outcome<FakeModel> _union;
    private OutcomeUnionCustom.Outcome<FakeModel> _unionCustom;
    private OutcomeUnionCustomExtreme.Outcome<FakeModel> _unionCustomExtreme;

    [Params(true, false)]
    public bool Success { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        FakeModel model = new();
        OutcomeRecordStruct.Error errorRecordStruct = new("fake");
        OutcomeStruct.Error errorStruct = new("fake");
        OutcomeReadonlyStruct.Error errorReadonlyStruct = new("fake");
        OutcomeClass.Error errorClass = new("fake");
        OutcomeRecordClass.Error errorRecordClass = new("fake");
        OutcomeUnion.Error errorUnion = new("fake");
        OutcomeUnionCustom.Error errorUnionCustom = new("fake");
        OutcomeUnionCustomExtreme.Error errorUnionCustomExtreme = new("fake");

        _recordStruct = Success ? new(model) : OutcomeRecordStruct.Outcome<FakeModel>.From(errorRecordStruct);
        _struct = Success ? new(model) : OutcomeStruct.Outcome<FakeModel>.From(errorStruct);
        _readonlyStruct = Success ? new(model) : OutcomeReadonlyStruct.Outcome<FakeModel>.From(errorReadonlyStruct);
        _class = Success ? new(model) : OutcomeClass.Outcome<FakeModel>.From(errorClass);
        _recordClass = Success ? new(model) : OutcomeRecordClass.Outcome<FakeModel>.From(errorRecordClass);
        _union = Success ? model : OutcomeUnion.Outcome<FakeModel>.From(errorUnion);
        _unionCustom = Success ? model : OutcomeUnionCustom.Outcome<FakeModel>.From(errorUnionCustom);
        _unionCustomExtreme = Success ? model : OutcomeUnionCustomExtreme.Outcome<FakeModel>.From(errorUnionCustomExtreme);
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
