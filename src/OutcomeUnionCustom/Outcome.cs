using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OutcomeUnionCustom;

// Hand-written union: real fields plus HasValue/TryGetValue, so no case is boxed.
// T must not overlap ImmutableArray<Error> (e.g. object) and a null success is read as a failure.
[Union]
public readonly struct Outcome<T> : IUnion
{
    private readonly T? _value;
    private readonly ImmutableArray<Error> _errors;

    // Do not remove: it looks redundant, but it is needed.
    // It tells "created with errors" apart from default(Outcome<T>), which has no value, even when the errors array is default.
    // Without it the constructor must test errors.IsDefault and swap in an empty array, which cost ~3.5 ns on every creation
    // (25x slower than the struct variants). With it the constructor is a plain store and the empty fallback happens on read.
    private readonly bool _isError;

    public Outcome(T value)
    {
        if(value is null)
        {
            return;
        }

        _value = value;
        IsSuccess = true;
    }

    public Outcome(ImmutableArray<Error> errors)
    {
        _errors = errors;
        _isError = true;
    }

    public readonly bool IsSuccess { get; }

    public object? Value => IsSuccess
        ? _value
        : _isError ? Errors : null;

    public bool HasValue => IsSuccess || _isError;

    public bool TryGetValue(out T value)
    {
        value = _value!;
        return IsSuccess;
    }

    public bool TryGetValue(out ImmutableArray<Error> value)
    {
        value = _isError && _errors.IsDefault ? [] : _errors;
        return _isError;
    }

    public T GetValue() => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Value can be retrieved only when the result is not an error");

    public ImmutableArray<Error> Errors => IsSuccess
        ? throw new InvalidOperationException("Errors can be retrieved only when the result is an error")
        : _errors.IsDefault ? [] : _errors;

    public static Outcome<T> From(Error error) => new(ImmutableArray.Create(error));

    public static Outcome<T> From(Error[] errors) => new(ImmutableArray.Create(errors.AsSpan()));

    public static Outcome<T> From(List<Error> errors) => new(ImmutableArray.Create(CollectionsMarshal.AsSpan(errors)));

    public static Outcome<T> From(IEnumerable<Error> errors) => new(ErrorCollection.Create(errors));

    public static Outcome<T> From(params ReadOnlySpan<Error> errors) => new(ImmutableArray.Create(errors));

    public static implicit operator Outcome<T>(Error error) => From(error);

    public static implicit operator Outcome<T>(Error[] errors) => From(errors);

    public static implicit operator Outcome<T>(List<Error> errors) => From(errors);

    public static implicit operator Outcome<T>(ReadOnlySpan<Error> errors) => From(errors);
}

// Hand-written union: real fields plus HasValue/TryGetValue, so no case is boxed. default is a success.
[Union]
public readonly struct Outcome : IUnion
{
    private readonly ImmutableArray<Error> _errors;

    // Do not remove: it looks redundant, but it is needed.
    // Success cannot be "errors.IsDefault", because a result created with a default array must still be an error.
    // The flag keeps default(Outcome) a success and lets the constructor be a plain store; testing errors.IsDefault there
    // and swapping in an empty array cost ~3.5 ns on every creation (25x slower than the struct variants).
    private bool _isError { get; }

    public Outcome(ImmutableArray<Error> errors)
    {
        _errors = errors;
        _isError = true;
    }

    public object? Value => IsSuccess ? null : Errors;

    public bool HasValue => _isError;

    public bool TryGetValue(out ImmutableArray<Error> value)
    {
        value = _isError && _errors.IsDefault ? [] : _errors;
        return _isError;
    }

    public bool IsSuccess => !_isError;

    public ImmutableArray<Error> Errors => IsSuccess
        ? throw new InvalidOperationException("Errors can be retrieved only when the result is an error")
        : _errors.IsDefault ? [] : _errors;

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
