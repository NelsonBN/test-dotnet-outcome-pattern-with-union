using System.Collections.Immutable;
using System.Linq;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Outcome.Benchmarks.Fakes;

namespace Outcome.Benchmarks.Tests;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class CreatingErrorsFromImmutableArrayValueOutcomeBenchmarks
{
    private const int ErrorsCount = 5;

    private ImmutableArray<OutcomeRecordStruct.Error> _errorsRecordStruct = default!;
    private ImmutableArray<OutcomeStruct.Error> _errorsStruct = default!;
    private ImmutableArray<OutcomeReadonlyStruct.Error> _errorsReadonlyStruct = default!;
    private ImmutableArray<OutcomeClass.Error> _errorsClass = default!;
    private ImmutableArray<OutcomeRecordClass.Error> _errorsRecordClass = default!;
    private ImmutableArray<OutcomeUnion.Error> _errorsUnion = default!;
    private ImmutableArray<OutcomeUnionCustom.Error> _errorsUnionCustom = default!;
    private ImmutableArray<OutcomeUnionCustomExtreme.Error> _errorsUnionCustomExtreme = default!;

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
    public OutcomeRecordStruct.Outcome<FakeModel> RecordStruct_CreateErrors() => new(_errorsRecordStruct);

    [Benchmark]
    public OutcomeStruct.Outcome<FakeModel> Struct_CreateErrors() => new(_errorsStruct);

    [Benchmark]
    public OutcomeReadonlyStruct.Outcome<FakeModel> ReadonlyStruct_CreateErrors() => new(_errorsReadonlyStruct);

    [Benchmark]
    public OutcomeClass.Outcome<FakeModel> Class_CreateErrors() => new(_errorsClass);

    [Benchmark]
    public OutcomeRecordClass.Outcome<FakeModel> RecordClass_CreateErrors() => new(_errorsRecordClass);

    [Benchmark]
    public OutcomeUnion.Outcome<FakeModel> Union_CreateErrors() => _errorsUnion;

    [Benchmark(Baseline = true)]
    public OutcomeUnionCustom.Outcome<FakeModel> UnionCustom_CreateErrors() => _errorsUnionCustom;

    [Benchmark]
    public OutcomeUnionCustomExtreme.Outcome<FakeModel> UnionCustomExtreme_CreateErrors() => _errorsUnionCustomExtreme;
}
