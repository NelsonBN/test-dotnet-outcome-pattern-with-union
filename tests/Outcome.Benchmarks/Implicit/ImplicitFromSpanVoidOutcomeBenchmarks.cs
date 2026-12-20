using System;
using System.Linq;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace Outcome.Benchmarks.Tests;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class ImplicitFromSpanVoidOutcomeBenchmarks
{
    private const int ErrorsCount = 5;

    private OutcomeRecordStruct.Error[] _errorsRecordStruct = default!;
    private OutcomeStruct.Error[] _errorsStruct = default!;
    private OutcomeReadonlyStruct.Error[] _errorsReadonlyStruct = default!;
    private OutcomeClass.Error[] _errorsClass = default!;
    private OutcomeRecordClass.Error[] _errorsRecordClass = default!;
    private OutcomeUnion.Error[] _errorsUnion = default!;
    private OutcomeUnionCustom.Error[] _errorsUnionCustom = default!;
    private OutcomeUnionCustomExtreme.Error[] _errorsUnionCustomExtreme = default!;

    [GlobalSetup]
    public void Setup()
    {
        _errorsRecordStruct = [.. Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeRecordStruct.Error($"fake{index}"))];
        _errorsStruct = [.. Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeStruct.Error($"fake{index}"))];
        _errorsReadonlyStruct = [.. Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeReadonlyStruct.Error($"fake{index}"))];
        _errorsClass = [.. Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeClass.Error($"fake{index}"))];
        _errorsRecordClass = [.. Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeRecordClass.Error($"fake{index}"))];
        _errorsUnion = [.. Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeUnion.Error($"fake{index}"))];
        _errorsUnionCustom = [.. Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeUnionCustom.Error($"fake{index}"))];
        _errorsUnionCustomExtreme = [.. Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeUnionCustomExtreme.Error($"fake{index}"))];
    }

    [Benchmark]
    public OutcomeRecordStruct.Outcome RecordStruct_CreateErrors()
    {
        ReadOnlySpan<OutcomeRecordStruct.Error> errors = _errorsRecordStruct;
        return errors;
    }

    [Benchmark]
    public OutcomeStruct.Outcome Struct_CreateErrors()
    {
        ReadOnlySpan<OutcomeStruct.Error> errors = _errorsStruct;
        return errors;
    }

    [Benchmark]
    public OutcomeReadonlyStruct.Outcome ReadonlyStruct_CreateErrors()
    {
        ReadOnlySpan<OutcomeReadonlyStruct.Error> errors = _errorsReadonlyStruct;
        return errors;
    }

    [Benchmark]
    public OutcomeClass.Outcome Class_CreateErrors()
    {
        ReadOnlySpan<OutcomeClass.Error> errors = _errorsClass;
        return errors;
    }

    [Benchmark]
    public OutcomeRecordClass.Outcome RecordClass_CreateErrors()
    {
        ReadOnlySpan<OutcomeRecordClass.Error> errors = _errorsRecordClass;
        return errors;
    }

    [Benchmark]
    public OutcomeUnion.Outcome Union_CreateErrors()
    {
        ReadOnlySpan<OutcomeUnion.Error> errors = _errorsUnion;
        return errors;
    }

    [Benchmark(Baseline = true)]
    public OutcomeUnionCustom.Outcome UnionCustom_CreateErrors()
    {
        ReadOnlySpan<OutcomeUnionCustom.Error> errors = _errorsUnionCustom;
        return errors;
    }

    [Benchmark]
    public OutcomeUnionCustomExtreme.Outcome UnionCustomExtreme_CreateErrors()
    {
        ReadOnlySpan<OutcomeUnionCustomExtreme.Error> errors = _errorsUnionCustomExtreme;
        return errors;
    }
}
