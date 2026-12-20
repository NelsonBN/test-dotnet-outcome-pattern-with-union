using System.Collections.Generic;
using System.Linq;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace Outcome.Benchmarks.Tests;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class CreatingErrorsFromHashSetVoidOutcomeBenchmarks
{
    private const int ErrorsCount = 5;

    private HashSet<OutcomeRecordStruct.Error> _errorsRecordStruct = default!;
    private HashSet<OutcomeStruct.Error> _errorsStruct = default!;
    private HashSet<OutcomeReadonlyStruct.Error> _errorsReadonlyStruct = default!;
    private HashSet<OutcomeClass.Error> _errorsClass = default!;
    private HashSet<OutcomeRecordClass.Error> _errorsRecordClass = default!;
    private HashSet<OutcomeUnion.Error> _errorsUnion = default!;
    private HashSet<OutcomeUnionCustom.Error> _errorsUnionCustom = default!;
    private HashSet<OutcomeUnionCustomExtreme.Error> _errorsUnionCustomExtreme = default!;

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
    public OutcomeRecordStruct.Outcome RecordStruct_CreateErrors() => OutcomeRecordStruct.Outcome.From(_errorsRecordStruct);

    [Benchmark]
    public OutcomeStruct.Outcome Struct_CreateErrors() => OutcomeStruct.Outcome.From(_errorsStruct);

    [Benchmark]
    public OutcomeReadonlyStruct.Outcome ReadonlyStruct_CreateErrors() => OutcomeReadonlyStruct.Outcome.From(_errorsReadonlyStruct);

    [Benchmark]
    public OutcomeClass.Outcome Class_CreateErrors() => OutcomeClass.Outcome.From(_errorsClass);

    [Benchmark]
    public OutcomeRecordClass.Outcome RecordClass_CreateErrors() => OutcomeRecordClass.Outcome.From(_errorsRecordClass);

    [Benchmark]
    public OutcomeUnion.Outcome Union_CreateErrors() => OutcomeUnion.Outcome.From(_errorsUnion);

    [Benchmark(Baseline = true)]
    public OutcomeUnionCustom.Outcome UnionCustom_CreateErrors() => OutcomeUnionCustom.Outcome.From(_errorsUnionCustom);

    [Benchmark]
    public OutcomeUnionCustomExtreme.Outcome UnionCustomExtreme_CreateErrors() => OutcomeUnionCustomExtreme.Outcome.From(_errorsUnionCustomExtreme);
}
