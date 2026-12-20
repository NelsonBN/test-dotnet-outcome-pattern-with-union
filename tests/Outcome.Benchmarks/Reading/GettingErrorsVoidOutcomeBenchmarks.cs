using System.Collections.Immutable;
using System.Linq;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace Outcome.Benchmarks.Tests;

/// <summary>Reads <c>Errors</c> from a failed result holding one error or several.</summary>
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class GettingErrorsVoidOutcomeBenchmarks
{
    private OutcomeRecordStruct.Outcome _recordStruct;
    private OutcomeStruct.Outcome _struct;
    private OutcomeReadonlyStruct.Outcome _readonlyStruct;
    private OutcomeClass.Outcome _class = null!;
    private OutcomeRecordClass.Outcome _recordClass = null!;
    private OutcomeUnion.Outcome _union;
    private OutcomeUnionCustom.Outcome _unionCustom;
    private OutcomeUnionCustomExtreme.Outcome _unionCustomExtreme;

    [Params(1, 5)]
    public int ErrorsCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        OutcomeRecordStruct.Error[] errorsRecordStruct = [.. Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeRecordStruct.Error($"fake{index}"))];
        OutcomeStruct.Error[] errorsStruct = [.. Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeStruct.Error($"fake{index}"))];
        OutcomeReadonlyStruct.Error[] errorsReadonlyStruct = [.. Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeReadonlyStruct.Error($"fake{index}"))];
        OutcomeClass.Error[] errorsClass = [.. Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeClass.Error($"fake{index}"))];
        OutcomeRecordClass.Error[] errorsRecordClass = [.. Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeRecordClass.Error($"fake{index}"))];
        OutcomeUnion.Error[] errorsUnion = [.. Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeUnion.Error($"fake{index}"))];
        OutcomeUnionCustom.Error[] errorsUnionCustom = [.. Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeUnionCustom.Error($"fake{index}"))];
        OutcomeUnionCustomExtreme.Error[] errorsUnionCustomExtreme = [.. Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeUnionCustomExtreme.Error($"fake{index}"))];

        _recordStruct = ErrorsCount == 1 ? OutcomeRecordStruct.Outcome.From(errorsRecordStruct[0]) : OutcomeRecordStruct.Outcome.From(errorsRecordStruct);
        _struct = ErrorsCount == 1 ? OutcomeStruct.Outcome.From(errorsStruct[0]) : OutcomeStruct.Outcome.From(errorsStruct);
        _readonlyStruct = ErrorsCount == 1 ? OutcomeReadonlyStruct.Outcome.From(errorsReadonlyStruct[0]) : OutcomeReadonlyStruct.Outcome.From(errorsReadonlyStruct);
        _class = ErrorsCount == 1 ? OutcomeClass.Outcome.From(errorsClass[0]) : OutcomeClass.Outcome.From(errorsClass);
        _recordClass = ErrorsCount == 1 ? OutcomeRecordClass.Outcome.From(errorsRecordClass[0]) : OutcomeRecordClass.Outcome.From(errorsRecordClass);
        _union = OutcomeUnion.Outcome.From(errorsUnion);
        _unionCustom = OutcomeUnionCustom.Outcome.From(errorsUnionCustom);
        _unionCustomExtreme = OutcomeUnionCustomExtreme.Outcome.From(errorsUnionCustomExtreme);
    }

    [Benchmark]
    public ImmutableArray<OutcomeRecordStruct.Error> RecordStruct_Errors() => _recordStruct.Errors;

    [Benchmark]
    public ImmutableArray<OutcomeStruct.Error> Struct_Errors() => _struct.Errors;

    [Benchmark]
    public ImmutableArray<OutcomeReadonlyStruct.Error> ReadonlyStruct_Errors() => _readonlyStruct.Errors;

    [Benchmark]
    public ImmutableArray<OutcomeClass.Error> Class_Errors() => _class.Errors;

    [Benchmark]
    public ImmutableArray<OutcomeRecordClass.Error> RecordClass_Errors() => _recordClass.Errors;

    [Benchmark]
    public ImmutableArray<OutcomeUnion.Error> Union_Errors() => _union.Errors;

    [Benchmark(Baseline = true)]
    public ImmutableArray<OutcomeUnionCustom.Error> UnionCustom_Errors() => _unionCustom.Errors;

    [Benchmark]
    public ImmutableArray<OutcomeUnionCustomExtreme.Error> UnionCustomExtreme_Errors() => _unionCustomExtreme.Errors;
}
