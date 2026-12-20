using System.Collections.Immutable;
using System.Runtime.InteropServices;

namespace OutcomeUnion;

// T must not overlap ImmutableArray<Error> (e.g. object) and a null success is read as a failure.
public union Outcome<T>(T, ImmutableArray<Error>)
{
    public bool IsSuccess => this is T;

    public T GetValue() => this switch
    {
        T value => value,
        ImmutableArray<Error> => throw new InvalidOperationException("Value can be retrieved only when the result is not an error"),
        null => throw new InvalidOperationException("Value can be retrieved only when the result is not an error"),
    };

    public ImmutableArray<Error> Errors => this switch
    {
        ImmutableArray<Error> errors => errors.IsDefault ? ImmutableArray<Error>.Empty : errors,
        T => throw new InvalidOperationException("Errors can be retrieved only when the result is an error"),
        null => ImmutableArray<Error>.Empty,
    };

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

public union Outcome(ImmutableArray<Error>)
{
    public bool IsSuccess => this is null;

    public ImmutableArray<Error> Errors => this switch
    {
        ImmutableArray<Error> errors => errors.IsDefault ? ImmutableArray<Error>.Empty : errors,
        null => throw new InvalidOperationException("Errors can be retrieved only when the result is an error"),
    };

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
