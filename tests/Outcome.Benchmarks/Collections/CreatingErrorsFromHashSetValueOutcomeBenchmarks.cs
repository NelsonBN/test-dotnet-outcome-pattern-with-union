using System.Collections.Generic;
using System.Linq;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Outcome.Benchmarks.Fakes;

namespace Outcome.Benchmarks.Tests;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class CreatingErrorsFromHashSetValueOutcomeBenchmarks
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
    public OutcomeRecordStruct.Outcome<FakeModel> RecordStruct_CreateErrors() => OutcomeRecordStruct.Outcome<FakeModel>.From(_errorsRecordStruct);

    [Benchmark]
    public OutcomeStruct.Outcome<FakeModel> Struct_CreateErrors() => OutcomeStruct.Outcome<FakeModel>.From(_errorsStruct);

    [Benchmark]
    public OutcomeReadonlyStruct.Outcome<FakeModel> ReadonlyStruct_CreateErrors() => OutcomeReadonlyStruct.Outcome<FakeModel>.From(_errorsReadonlyStruct);

    [Benchmark]
    public OutcomeClass.Outcome<FakeModel> Class_CreateErrors() => OutcomeClass.Outcome<FakeModel>.From(_errorsClass);

    [Benchmark]
    public OutcomeRecordClass.Outcome<FakeModel> RecordClass_CreateErrors() => OutcomeRecordClass.Outcome<FakeModel>.From(_errorsRecordClass);

    [Benchmark]
    public OutcomeUnion.Outcome<FakeModel> Union_CreateErrors() => OutcomeUnion.Outcome<FakeModel>.From(_errorsUnion);

    [Benchmark(Baseline = true)]
    public OutcomeUnionCustom.Outcome<FakeModel> UnionCustom_CreateErrors() => OutcomeUnionCustom.Outcome<FakeModel>.From(_errorsUnionCustom);

    [Benchmark]
    public OutcomeUnionCustomExtreme.Outcome<FakeModel> UnionCustomExtreme_CreateErrors() => OutcomeUnionCustomExtreme.Outcome<FakeModel>.From(_errorsUnionCustomExtreme);
}
