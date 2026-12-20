using System.Collections.Immutable;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Outcome.Benchmarks.Fakes;

namespace Outcome.Benchmarks.Switching;

/// <summary>
/// Consumes a value result by case: the unions use a <c>switch</c> expression, the other variants the equivalent <c>TryGetValue</c> chain.
/// For <c>UnionCustom</c> this shows which members the compiler picks and whether <c>object? Value</c> boxes.
/// </summary>
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class SwitchingValueOutcomeBenchmarks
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
    public int RecordStruct_Switch()
    {
        if(_recordStruct.TryGetValue(out FakeModel value))
        {
            return value.Id;
        }

        return _recordStruct.TryGetValue(out ImmutableArray<OutcomeRecordStruct.Error> errors) ? errors.Length : -1;
    }

    [Benchmark]
    public int Struct_Switch()
    {
        if(_struct.TryGetValue(out FakeModel value))
        {
            return value.Id;
        }

        return _struct.TryGetValue(out ImmutableArray<OutcomeStruct.Error> errors) ? errors.Length : -1;
    }

    [Benchmark]
    public int ReadonlyStruct_Switch()
    {
        if(_readonlyStruct.TryGetValue(out FakeModel value))
        {
            return value.Id;
        }

        return _readonlyStruct.TryGetValue(out ImmutableArray<OutcomeReadonlyStruct.Error> errors) ? errors.Length : -1;
    }

    [Benchmark]
    public int Class_Switch()
    {
        if(_class.TryGetValue(out FakeModel value))
        {
            return value.Id;
        }

        return _class.TryGetValue(out ImmutableArray<OutcomeClass.Error> errors) ? errors.Length : -1;
    }

    [Benchmark]
    public int RecordClass_Switch()
    {
        if(_recordClass.TryGetValue(out FakeModel value))
        {
            return value.Id;
        }

        return _recordClass.TryGetValue(out ImmutableArray<OutcomeRecordClass.Error> errors) ? errors.Length : -1;
    }

    [Benchmark]
    public int Union_Switch()
        => _union switch
        {
            FakeModel value => value.Id,
            ImmutableArray<OutcomeUnion.Error> errors => errors.Length,
            null => -1,
        };

    [Benchmark(Baseline = true)]
    public int UnionCustom_Switch()
        => _unionCustom switch
        {
            FakeModel value => value.Id,
            ImmutableArray<OutcomeUnionCustom.Error> errors => errors.Length,
            null => -1,
        };

    [Benchmark]
    public int UnionCustomExtreme_Switch()
        => _unionCustomExtreme switch
        {
            FakeModel value => value.Id,
            ImmutableArray<OutcomeUnionCustomExtreme.Error> errors => errors.Length,
            null => -1,
        };
}
