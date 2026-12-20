using System.Collections.Generic;
using System.Linq;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace Outcome.Benchmarks.Tests;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class CreatingErrorsFromLazyVoidOutcomeBenchmarks
{
    private const int ErrorsCount = 5;

    private IEnumerable<OutcomeRecordStruct.Error> _errorsRecordStruct = default!;
    private IEnumerable<OutcomeStruct.Error> _errorsStruct = default!;
    private IEnumerable<OutcomeReadonlyStruct.Error> _errorsReadonlyStruct = default!;
    private IEnumerable<OutcomeClass.Error> _errorsClass = default!;
    private IEnumerable<OutcomeRecordClass.Error> _errorsRecordClass = default!;
    private IEnumerable<OutcomeUnion.Error> _errorsUnion = default!;
    private IEnumerable<OutcomeUnionCustom.Error> _errorsUnionCustom = default!;
    private IEnumerable<OutcomeUnionCustomExtreme.Error> _errorsUnionCustomExtreme = default!;

    [GlobalSetup]
    public void Setup()
    {
        _errorsRecordStruct = Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeRecordStruct.Error($"fake{index}")).ToArray().Where(static _ => true);
        _errorsStruct = Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeStruct.Error($"fake{index}")).ToArray().Where(static _ => true);
        _errorsReadonlyStruct = Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeReadonlyStruct.Error($"fake{index}")).ToArray().Where(static _ => true);
        _errorsClass = Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeClass.Error($"fake{index}")).ToArray().Where(static _ => true);
        _errorsRecordClass = Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeRecordClass.Error($"fake{index}")).ToArray().Where(static _ => true);
        _errorsUnion = Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeUnion.Error($"fake{index}")).ToArray().Where(static _ => true);
        _errorsUnionCustom = Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeUnionCustom.Error($"fake{index}")).ToArray().Where(static _ => true);
        _errorsUnionCustomExtreme = Enumerable.Range(1, ErrorsCount).Select(static index => new OutcomeUnionCustomExtreme.Error($"fake{index}")).ToArray().Where(static _ => true);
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
