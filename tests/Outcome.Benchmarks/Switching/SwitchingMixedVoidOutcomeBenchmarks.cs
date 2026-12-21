using System;
using System.Collections.Immutable;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace Outcome.Benchmarks.Switching;

/// <summary>
/// Consumes a void result by case over a sequence of results where success and error are mixed (the share of successes is a parameter),
/// as a service would see them. The input is the same for every variant: a fixed seed gives the same order of successes and errors.
/// The unions use a <c>switch</c> expression, the other variants the equivalent <c>TryGetValue</c> test.
/// </summary>
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class SwitchingMixedVoidOutcomeBenchmarks
{
    private const int Count = 1024;

    private OutcomeRecordStruct.Outcome[] _recordStruct = null!;
    private OutcomeStruct.Outcome[] _struct = null!;
    private OutcomeReadonlyStruct.Outcome[] _readonlyStruct = null!;
    private OutcomeClass.Outcome[] _class = null!;
    private OutcomeRecordClass.Outcome[] _recordClass = null!;
    private OutcomeUnion.Outcome[] _union = null!;
    private OutcomeUnionCustom.Outcome[] _unionCustom = null!;
    private OutcomeUnionCustomExtreme.Outcome[] _unionCustomExtreme = null!;

    [Params(50, 90, 99)]
    public int SuccessPercent { get; set; }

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

        _recordStruct = new OutcomeRecordStruct.Outcome[Count];
        _struct = new OutcomeStruct.Outcome[Count];
        _readonlyStruct = new OutcomeReadonlyStruct.Outcome[Count];
        _class = new OutcomeClass.Outcome[Count];
        _recordClass = new OutcomeRecordClass.Outcome[Count];
        _union = new OutcomeUnion.Outcome[Count];
        _unionCustom = new OutcomeUnionCustom.Outcome[Count];
        _unionCustomExtreme = new OutcomeUnionCustomExtreme.Outcome[Count];

        var random = new Random(20261221);
        for(var i = 0; i < Count; i++)
        {
            var success = random.Next(100) < SuccessPercent;

            _recordStruct[i] = success ? new() : OutcomeRecordStruct.Outcome.From(errorRecordStruct);
            _struct[i] = success ? new() : OutcomeStruct.Outcome.From(errorStruct);
            _readonlyStruct[i] = success ? new() : OutcomeReadonlyStruct.Outcome.From(errorReadonlyStruct);
            _class[i] = success ? new() : OutcomeClass.Outcome.From(errorClass);
            _recordClass[i] = success ? new() : OutcomeRecordClass.Outcome.From(errorRecordClass);
            _union[i] = success ? new OutcomeUnion.Outcome() : OutcomeUnion.Outcome.From(errorUnion);
            _unionCustom[i] = success ? new OutcomeUnionCustom.Outcome() : OutcomeUnionCustom.Outcome.From(errorUnionCustom);
            _unionCustomExtreme[i] = success ? new OutcomeUnionCustomExtreme.Outcome() : OutcomeUnionCustomExtreme.Outcome.From(errorUnionCustomExtreme);
        }
    }

    [Benchmark(OperationsPerInvoke = Count)]
    public int RecordStruct_Switch()
    {
        var sum = 0;
        var items = _recordStruct;
        for(var i = 0; i < items.Length; i++)
        {
            sum += items[i].TryGetValue(out ImmutableArray<OutcomeRecordStruct.Error> errors) ? errors.Length : 0;
        }

        return sum;
    }

    [Benchmark(OperationsPerInvoke = Count)]
    public int Struct_Switch()
    {
        var sum = 0;
        var items = _struct;
        for(var i = 0; i < items.Length; i++)
        {
            sum += items[i].TryGetValue(out ImmutableArray<OutcomeStruct.Error> errors) ? errors.Length : 0;
        }

        return sum;
    }

    [Benchmark(OperationsPerInvoke = Count)]
    public int ReadonlyStruct_Switch()
    {
        var sum = 0;
        var items = _readonlyStruct;
        for(var i = 0; i < items.Length; i++)
        {
            sum += items[i].TryGetValue(out ImmutableArray<OutcomeReadonlyStruct.Error> errors) ? errors.Length : 0;
        }

        return sum;
    }

    [Benchmark(OperationsPerInvoke = Count)]
    public int Class_Switch()
    {
        var sum = 0;
        var items = _class;
        for(var i = 0; i < items.Length; i++)
        {
            sum += items[i].TryGetValue(out ImmutableArray<OutcomeClass.Error> errors) ? errors.Length : 0;
        }

        return sum;
    }

    [Benchmark(OperationsPerInvoke = Count)]
    public int RecordClass_Switch()
    {
        var sum = 0;
        var items = _recordClass;
        for(var i = 0; i < items.Length; i++)
        {
            sum += items[i].TryGetValue(out ImmutableArray<OutcomeRecordClass.Error> errors) ? errors.Length : 0;
        }

        return sum;
    }

    [Benchmark(OperationsPerInvoke = Count)]
    public int Union_Switch()
    {
        var sum = 0;
        var items = _union;
        for(var i = 0; i < items.Length; i++)
        {
            sum += items[i] switch
            {
                ImmutableArray<OutcomeUnion.Error> errors => errors.Length,
                null => 0,
            };
        }

        return sum;
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count)]
    public int UnionCustom_Switch()
    {
        var sum = 0;
        var items = _unionCustom;
        for(var i = 0; i < items.Length; i++)
        {
            sum += items[i] switch
            {
                ImmutableArray<OutcomeUnionCustom.Error> errors => errors.Length,
                null => 0,
            };
        }

        return sum;
    }

    [Benchmark(OperationsPerInvoke = Count)]
    public int UnionCustomExtreme_Switch()
    {
        var sum = 0;
        var items = _unionCustomExtreme;
        for(var i = 0; i < items.Length; i++)
        {
            sum += items[i] switch
            {
                ImmutableArray<OutcomeUnionCustomExtreme.Error> errors => errors.Length,
                null => 0,
            };
        }

        return sum;
    }
}
