using System.Collections.Immutable;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace Outcome.Benchmarks.Switching;

/// <summary>
/// Consumes a void result by case: the unions use a <c>switch</c> expression, the other variants the equivalent <c>TryGetValue</c> test.
/// For <c>UnionCustom</c> this shows which members the compiler picks and whether <c>object? Value</c> boxes.
/// </summary>
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class SwitchingVoidOutcomeBenchmarks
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
    public int RecordStruct_Switch()
        => _recordStruct.TryGetValue(out var errors) ? errors.Length : 0;

    [Benchmark]
    public int Struct_Switch()
        => _struct.TryGetValue(out var errors) ? errors.Length : 0;

    [Benchmark]
    public int ReadonlyStruct_Switch()
        => _readonlyStruct.TryGetValue(out var errors) ? errors.Length : 0;

    [Benchmark]
    public int Class_Switch()
        => _class.TryGetValue(out var errors) ? errors.Length : 0;

    [Benchmark]
    public int RecordClass_Switch()
        => _recordClass.TryGetValue(out var errors) ? errors.Length : 0;

    [Benchmark]
    public int Union_Switch()
        => _union switch
        {
            ImmutableArray<OutcomeUnion.Error> errors => errors.Length,
            null => 0,
        };

    [Benchmark(Baseline = true)]
    public int UnionCustom_Switch()
        => _unionCustom switch
        {
            ImmutableArray<OutcomeUnionCustom.Error> errors => errors.Length,
            null => 0,
        };

    [Benchmark]
    public int UnionCustomExtreme_Switch()
        => _unionCustomExtreme switch
        {
            ImmutableArray<OutcomeUnionCustomExtreme.Error> errors => errors.Length,
            null => 0,
        };
}
