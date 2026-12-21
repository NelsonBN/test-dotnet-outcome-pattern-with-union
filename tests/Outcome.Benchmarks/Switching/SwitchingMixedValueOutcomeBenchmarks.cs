using System;
using System.Collections.Immutable;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Outcome.Benchmarks.Fakes;

namespace Outcome.Benchmarks.Switching;

/// <summary>
/// Consumes a value result by case over a sequence of results where success and error are mixed (the share of successes is a parameter),
/// as a service would see them. The input is the same for every variant: a fixed seed gives the same order of successes and errors.
/// The unions use a <c>switch</c> expression, the other variants the equivalent <c>TryGetValue</c> test.
/// </summary>
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class SwitchingMixedValueOutcomeBenchmarks
{
    private const int Count = 1024;

    private OutcomeRecordStruct.Outcome<FakeModel>[] _recordStruct = null!;
    private OutcomeStruct.Outcome<FakeModel>[] _struct = null!;
    private OutcomeReadonlyStruct.Outcome<FakeModel>[] _readonlyStruct = null!;
    private OutcomeClass.Outcome<FakeModel>[] _class = null!;
    private OutcomeRecordClass.Outcome<FakeModel>[] _recordClass = null!;
    private OutcomeUnion.Outcome<FakeModel>[] _union = null!;
    private OutcomeUnionCustom.Outcome<FakeModel>[] _unionCustom = null!;
    private OutcomeUnionCustomExtreme.Outcome<FakeModel>[] _unionCustomExtreme = null!;

    [Params(50, 90, 99)]
    public int SuccessPercent { get; set; }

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

        _recordStruct = new OutcomeRecordStruct.Outcome<FakeModel>[Count];
        _struct = new OutcomeStruct.Outcome<FakeModel>[Count];
        _readonlyStruct = new OutcomeReadonlyStruct.Outcome<FakeModel>[Count];
        _class = new OutcomeClass.Outcome<FakeModel>[Count];
        _recordClass = new OutcomeRecordClass.Outcome<FakeModel>[Count];
        _union = new OutcomeUnion.Outcome<FakeModel>[Count];
        _unionCustom = new OutcomeUnionCustom.Outcome<FakeModel>[Count];
        _unionCustomExtreme = new OutcomeUnionCustomExtreme.Outcome<FakeModel>[Count];

        var random = new Random(20261221);
        for(var i = 0; i < Count; i++)
        {
            var success = random.Next(100) < SuccessPercent;

            _recordStruct[i] = success ? new(model) : OutcomeRecordStruct.Outcome<FakeModel>.From(errorRecordStruct);
            _struct[i] = success ? new(model) : OutcomeStruct.Outcome<FakeModel>.From(errorStruct);
            _readonlyStruct[i] = success ? new(model) : OutcomeReadonlyStruct.Outcome<FakeModel>.From(errorReadonlyStruct);
            _class[i] = success ? new(model) : OutcomeClass.Outcome<FakeModel>.From(errorClass);
            _recordClass[i] = success ? new(model) : OutcomeRecordClass.Outcome<FakeModel>.From(errorRecordClass);
            _union[i] = success ? model : OutcomeUnion.Outcome<FakeModel>.From(errorUnion);
            _unionCustom[i] = success ? model : OutcomeUnionCustom.Outcome<FakeModel>.From(errorUnionCustom);
            _unionCustomExtreme[i] = success ? model : OutcomeUnionCustomExtreme.Outcome<FakeModel>.From(errorUnionCustomExtreme);
        }
    }

    [Benchmark(OperationsPerInvoke = Count)]
    public int RecordStruct_Switch()
    {
        var sum = 0;
        var items = _recordStruct;
        for(var i = 0; i < items.Length; i++)
        {
            if(items[i].TryGetValue(out FakeModel value))
            {
                sum += value.Id;
            }
            else
            {
                sum += items[i].TryGetValue(out ImmutableArray<OutcomeRecordStruct.Error> errors) ? errors.Length : -1;
            }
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
            if(items[i].TryGetValue(out FakeModel value))
            {
                sum += value.Id;
            }
            else
            {
                sum += items[i].TryGetValue(out ImmutableArray<OutcomeStruct.Error> errors) ? errors.Length : -1;
            }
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
            if(items[i].TryGetValue(out FakeModel value))
            {
                sum += value.Id;
            }
            else
            {
                sum += items[i].TryGetValue(out ImmutableArray<OutcomeReadonlyStruct.Error> errors) ? errors.Length : -1;
            }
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
            if(items[i].TryGetValue(out FakeModel value))
            {
                sum += value.Id;
            }
            else
            {
                sum += items[i].TryGetValue(out ImmutableArray<OutcomeClass.Error> errors) ? errors.Length : -1;
            }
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
            if(items[i].TryGetValue(out FakeModel value))
            {
                sum += value.Id;
            }
            else
            {
                sum += items[i].TryGetValue(out ImmutableArray<OutcomeRecordClass.Error> errors) ? errors.Length : -1;
            }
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
                FakeModel value => value.Id,
                ImmutableArray<OutcomeUnion.Error> errors => errors.Length,
                null => -1,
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
                FakeModel value => value.Id,
                ImmutableArray<OutcomeUnionCustom.Error> errors => errors.Length,
                null => -1,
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
                FakeModel value => value.Id,
                ImmutableArray<OutcomeUnionCustomExtreme.Error> errors => errors.Length,
                null => -1,
            };
        }

        return sum;
    }
}
