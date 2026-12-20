using System.Collections.Immutable;
using System.Runtime.InteropServices;

namespace OutcomeRecordClass;

public sealed record class Outcome<TValue>
{
    public bool IsSuccess { get; private set; }

    private readonly TValue? _value;
    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Value can be retrieved only when the result is not an error");

    private readonly ImmutableArray<Error> _errors;
    public ImmutableArray<Error> Errors => IsSuccess
        ? throw new InvalidOperationException("Errors can be retrieved only when the result is an error")
        : _errors.IsDefault ? ImmutableArray<Error>.Empty : _errors;

    public Outcome(TValue value)
    {
        _value = value;
        _errors = default;
        IsSuccess = true;
    }

    public Outcome(ImmutableArray<Error> errors)
    {
        _value = default;
        _errors = errors;
        IsSuccess = false;
    }

    public bool HasValue => true;

    public bool TryGetValue(out TValue value)
    {
        value = _value!;
        return IsSuccess;
    }

    public bool TryGetValue(out ImmutableArray<Error> errors)
    {
        errors = _errors.IsDefault ? ImmutableArray<Error>.Empty : _errors;
        return !IsSuccess;
    }

    public static Outcome<TValue> From(Error error) => new(ImmutableArray.Create(error));

    public static Outcome<TValue> From(Error[] errors) => new(ImmutableArray.Create(errors.AsSpan()));

    public static Outcome<TValue> From(List<Error> errors) => new(ImmutableArray.Create(CollectionsMarshal.AsSpan(errors)));

    public static Outcome<TValue> From(IEnumerable<Error> errors) => new(ErrorCollection.Create(errors));

    public static Outcome<TValue> From(params ReadOnlySpan<Error> errors) => new(ImmutableArray.Create(errors));

    public static implicit operator Outcome<TValue>(Error error) => From(error);

    public static implicit operator Outcome<TValue>(Error[] errors) => From(errors);

    public static implicit operator Outcome<TValue>(List<Error> errors) => From(errors);

    public static implicit operator Outcome<TValue>(ReadOnlySpan<Error> errors) => From(errors);
}

public sealed record class Outcome
{
    public bool IsSuccess { get; private set; }

    private readonly ImmutableArray<Error> _errors;
    public ImmutableArray<Error> Errors => IsSuccess
        ? throw new InvalidOperationException("Errors can be retrieved only when the result is an error")
        : _errors.IsDefault ? ImmutableArray<Error>.Empty : _errors;

    public Outcome()
    {
        _errors = default;
        IsSuccess = true;
    }

    public Outcome(ImmutableArray<Error> errors)
    {
        _errors = errors;
        IsSuccess = false;
    }

    public bool HasValue => !IsSuccess;

    public bool TryGetValue(out ImmutableArray<Error> errors)
    {
        errors = _errors.IsDefault ? ImmutableArray<Error>.Empty : _errors;
        return !IsSuccess;
    }

    public static Outcome From(Error error) => new(ImmutableArray.Create(error));

    public static Outcome From(Error[] errors) => new(ImmutableArray.Create(errors.AsSpan()));

    public static Outcome From(List<Error> errors) => new(ImmutableArray.Create(CollectionsMarshal.AsSpan(errors)));

    public static Outcome From(IEnumerable<Error> errors) => new(ErrorCollection.Create(errors));

    public static Outcome From(params ReadOnlySpan<Error> errors) => new(ImmutableArray.Create(errors));

    public static implicit operator Outcome(Error error) => From(error);

    public static implicit operator Outcome(Error[] errors) => From(errors);

    public static implicit operator Outcome(List<Error> errors) => From(errors);

    public static implicit operator Outcome(ReadOnlySpan<Error> errors) => From(errors);
}
