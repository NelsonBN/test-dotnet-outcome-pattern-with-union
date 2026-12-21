using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OutcomeUnionCustomExtreme;

// Hand-written union: real fields plus HasValue/TryGetValue, so no case is boxed.
// T must not overlap ImmutableArray<Error> (e.g. object) and a null success is read as a failure.
[Union]
public readonly struct Outcome<T> : IUnion
{
    private readonly T? _value;
    private readonly ImmutableArray<Error> _errors;

    // Do not remove: it tells "created with errors" apart from default(Outcome<T>), which has no value, even when the errors array is default.
    // It keeps the constructor a plain store; the empty fallback happens on read.
    private readonly bool _isError;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Outcome(T value)
    {
        if(value is null)
        {
            return;
        }

        _value = value;
        IsSuccess = true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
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

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryGetValue(out T value)
    {
        value = _value!;
        return IsSuccess;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryGetValue(out ImmutableArray<Error> value)
    {
        value = _isError && _errors.IsDefault ? [] : _errors;
        return _isError;
    }

    public T GetValue() => IsSuccess
        ? _value!
        : ThrowHelper.NoValue<T>();

    public ImmutableArray<Error> Errors => IsSuccess
        ? ThrowHelper.NoErrors()
        : _errors.IsDefault ? [] : _errors;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Outcome<T> From(Error error) => new([error]);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Outcome<T> From(Error[] errors) => new([.. errors]);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Outcome<T> From(List<Error> errors) => new([.. CollectionsMarshal.AsSpan(errors)]);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Outcome<T> From(IEnumerable<Error> errors) => new(ErrorCollection.Create(errors));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Outcome<T> From(params ReadOnlySpan<Error> errors) => new([.. errors]);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Outcome<T>(Error error) => From(error);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Outcome<T>(Error[] errors) => From(errors);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Outcome<T>(List<Error> errors) => From(errors);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Outcome<T>(ReadOnlySpan<Error> errors) => From(errors);
}

// Hand-written union: real fields plus HasValue/TryGetValue, so no case is boxed. default is a success.
[Union]
[method: MethodImpl(MethodImplOptions.AggressiveInlining)]
public readonly struct Outcome(ImmutableArray<Error> errors) : IUnion
{
    private readonly ImmutableArray<Error> _errors = errors;

    // Do not remove: success cannot be "errors.IsDefault", because a result created with a default array must still be an error.
    // The flag keeps default(Outcome) a success and the constructor a plain store.
    private bool _isError { get; } = true;

    public object? Value => IsSuccess ? null : Errors;

    public bool HasValue => _isError;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryGetValue(out ImmutableArray<Error> value)
    {
        value = _isError && _errors.IsDefault ? [] : _errors;
        return _isError;
    }

    public bool IsSuccess => !_isError;

    public ImmutableArray<Error> Errors => IsSuccess
        ? ThrowHelper.NoErrors()
        : _errors.IsDefault ? [] : _errors;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Outcome From(Error error) => new([error]);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Outcome From(Error[] errors) => new([.. errors]);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Outcome From(List<Error> errors) => new([.. CollectionsMarshal.AsSpan(errors)]);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Outcome From(IEnumerable<Error> errors) => new(ErrorCollection.Create(errors));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Outcome From(params ReadOnlySpan<Error> errors) => new([.. errors]);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Outcome(Error error) => From(error);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Outcome(Error[] errors) => From(errors);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Outcome(List<Error> errors) => From(errors);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Outcome(ReadOnlySpan<Error> errors) => From(errors);
}

// The throws live here, out of line, so the hot members stay small and inline well.
file static class ThrowHelper
{
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T NoValue<T>() => throw new InvalidOperationException("Value can be retrieved only when the result is not an error");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static ImmutableArray<Error> NoErrors() => throw new InvalidOperationException("Errors can be retrieved only when the result is an error");
}
