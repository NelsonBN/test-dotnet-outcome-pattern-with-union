using System.Collections.Immutable;
using System.Runtime.InteropServices;

namespace OutcomeUnionCustomExtreme.Tests;

public sealed class OutcomeTests
{
    private static readonly Error _first = new("first");
    private static readonly Error _second = new("second");

    private const string VALUE_MESSAGE = "*Value can be retrieved only when the result is not an error*";
    private const string ERRORS_MESSAGE = "*Errors can be retrieved only when the result is an error*";

    [Fact]
    public void Given_Value_When_Constructed_Then_IsSuccessAndValueIsReturned()
    {
        // Arrange
        var result = new Outcome<string>("ok");

        // Act
        var value = result.GetValue();

        // Assert
        result.IsSuccess.Should().BeTrue();
        value.Should().Be("ok");
    }

    [Fact]
    public void Given_NullValue_When_Constructed_Then_OutcomeHasNoValue()
    {
        // Arrange
        var result = new Outcome<string?>((string?)null);

        // Act
        var hasValue = result.HasValue;

        // Assert
        result.IsSuccess.Should().BeFalse();
        hasValue.Should().BeFalse();
    }

    [Fact]
    public void Given_SuccessfulOutcome_When_ErrorsRead_Then_Throws()
    {
        // Arrange
        var result = new Outcome<string>("ok");

        // Act & Assert
        var act = () => result.Errors;
        act.Should().Throw<InvalidOperationException>().WithMessage(ERRORS_MESSAGE);
    }

    [Fact]
    public void Given_ErrorsArray_When_Constructed_Then_IsFailureAndErrorsAreTheSameArray()
    {
        // Arrange
        ImmutableArray<Error> errors = [_first, _second];
        var result = new Outcome<string>(errors);

        // Act
        var actual = result.Errors;

        // Assert
        result.IsSuccess.Should().BeFalse();
        ImmutableCollectionsMarshal.AsArray(actual).Should().BeSameAs(ImmutableCollectionsMarshal.AsArray(errors));
    }

    [Fact]
    public void Given_DefaultErrorsArray_When_Constructed_Then_ErrorsAreEmpty()
    {
        // Arrange
        var result = new Outcome<string>(default(ImmutableArray<Error>));

        // Act
        var actual = result.Errors;

        // Assert
        result.IsSuccess.Should().BeFalse();
        actual.IsDefault.Should().BeFalse();
        actual.Should().BeEmpty();
    }

    [Fact]
    public void Given_FailedOutcome_When_ValueRead_Then_Throws()
    {
        // Arrange
        Outcome<string> result = _first;

        // Act & Assert
        var act = () => result.GetValue();
        act.Should().Throw<InvalidOperationException>().WithMessage(VALUE_MESSAGE);
    }

    [Fact]
    public void Given_Error_When_From_Then_OutcomeHoldsThatError()
    {
        // Act
        var result = Outcome<string>.From(_first);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Errors.Should().Equal(_first);
    }

    [Fact]
    public void Given_ErrorArray_When_From_Then_OutcomeHoldsCopyOfErrors()
    {
        // Arrange
        Error[] errors = [_first, _second];

        // Act
        var result = Outcome<string>.From(errors);
        errors[0] = _second;

        // Assert
        result.Errors.Should().Equal(_first, _second);
    }

    [Fact]
    public void Given_ErrorList_When_From_Then_OutcomeHoldsCopyOfErrors()
    {
        // Arrange
        List<Error> errors = [_first, _second];

        // Act
        var result = Outcome<string>.From(errors);
        errors[0] = _second;

        // Assert
        result.Errors.Should().Equal(_first, _second);
    }

    [Fact]
    public void Given_ErrorEnumerable_When_From_Then_OutcomeHoldsErrors()
    {
        // Arrange
        IEnumerable<Error> errors = new Queue<Error>([_first, _second]);

        // Act
        var result = Outcome<string>.From(errors);

        // Assert
        result.Errors.Should().Equal(_first, _second);
    }

    [Fact]
    public void Given_ErrorSpan_When_From_Then_OutcomeHoldsCopyOfErrors()
    {
        // Arrange
        Error[] errors = [_first, _second];

        // Act
        var result = Outcome<string>.From(errors.AsSpan());
        errors[0] = _second;

        // Assert
        result.Errors.Should().Equal(_first, _second);
    }

    [Fact]
    public void Given_ParamsErrors_When_From_Then_OutcomeHoldsErrors()
    {
        // Act
        var result = Outcome<string>.From(_first, _second);

        // Assert
        result.Errors.Should().Equal(_first, _second);
    }

    [Fact]
    public void Given_Error_When_ImplicitlyConverted_Then_OutcomeHoldsThatError()
    {
        // Act
        Outcome<string> result = _first;

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Errors.Should().Equal(_first);
    }

    [Fact]
    public void Given_ErrorArray_When_ImplicitlyConverted_Then_OutcomeHoldsErrors()
    {
        // Arrange
        Error[] errors = [_first, _second];

        // Act
        Outcome<string> result = errors;

        // Assert
        result.Errors.Should().Equal(_first, _second);
    }

    [Fact]
    public void Given_ErrorList_When_ImplicitlyConverted_Then_OutcomeHoldsErrors()
    {
        // Arrange
        List<Error> errors = [_first, _second];

        // Act
        Outcome<string> result = errors;

        // Assert
        result.Errors.Should().Equal(_first, _second);
    }

    [Fact]
    public void Given_ErrorSpan_When_ImplicitlyConverted_Then_OutcomeHoldsErrors()
    {
        // Arrange
        Error[] errors = [_first, _second];

        // Act
        Outcome<string> result = errors.AsSpan();

        // Assert
        result.Errors.Should().Equal(_first, _second);
    }

    [Fact]
    public void Given_SuccessfulOutcome_When_TryGetValue_Then_ReturnsValue()
    {
        // Arrange
        var result = new Outcome<string>("ok");

        // Act
        var found = result.TryGetValue(out string value);

        // Assert
        found.Should().BeTrue();
        value.Should().Be("ok");
    }

    [Fact]
    public void Given_SuccessfulOutcome_When_TryGetValueErrors_Then_ReturnsFalseWithEmptyErrors()
    {
        // Arrange
        var result = new Outcome<string>("ok");

        // Act
        var found = result.TryGetValue(out ImmutableArray<Error> errors);

        // Assert
        found.Should().BeFalse();
        errors.IsDefault.Should().BeFalse();
        errors.Should().BeEmpty();
    }

    [Fact]
    public void Given_FailedOutcome_When_TryGetValue_Then_ReturnsFalse()
    {
        // Arrange
        Outcome<string> result = _first;

        // Act
        var found = result.TryGetValue(out string _);

        // Assert
        found.Should().BeFalse();
    }

    [Fact]
    public void Given_FailedOutcome_When_TryGetValueErrors_Then_ReturnsErrors()
    {
        // Arrange
        Outcome<string> result = _first;

        // Act
        var found = result.TryGetValue(out ImmutableArray<Error> errors);

        // Assert
        found.Should().BeTrue();
        errors.Should().Equal(_first);
    }

    [Fact]
    public void Given_AnyOutcome_When_HasValueRead_Then_IsTrue()
    {
        // Arrange
        var result = new Outcome<string>("ok");

        // Act
        var hasValue = result.HasValue;

        // Assert
        hasValue.Should().BeTrue();
    }


    [Fact]
    public void Given_NoErrors_When_VoidConstructed_Then_IsSuccess()
    {
        // Act
        var result = new Outcome();

        // Assert
        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public void Given_SuccessfulVoidOutcome_When_ErrorsRead_Then_Throws()
    {
        // Arrange
        var result = new Outcome();

        // Act & Assert
        var act = () => result.Errors;
        act.Should().Throw<InvalidOperationException>().WithMessage(ERRORS_MESSAGE);
    }

    [Fact]
    public void Given_ErrorsArray_When_VoidConstructed_Then_IsFailureAndErrorsAreTheSameArray()
    {
        // Arrange
        ImmutableArray<Error> errors = [_first, _second];
        var result = new Outcome(errors);

        // Act
        var actual = result.Errors;

        // Assert
        result.IsSuccess.Should().BeFalse();
        ImmutableCollectionsMarshal.AsArray(actual).Should().BeSameAs(ImmutableCollectionsMarshal.AsArray(errors));
    }

    [Fact]
    public void Given_DefaultErrorsArray_When_VoidConstructed_Then_ErrorsAreEmpty()
    {
        // Arrange
        ImmutableArray<Error> errors = default;
        var result = new Outcome(errors);

        // Act
        var actual = result.Errors;

        // Assert
        result.IsSuccess.Should().BeFalse();
        actual.Should().BeEmpty();
    }

    [Fact]
    public void Given_Error_When_VoidFrom_Then_OutcomeHoldsThatError()
    {
        // Act
        var result = Outcome.From(_first);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Errors.Should().Equal(_first);
    }

    [Fact]
    public void Given_ErrorArray_When_VoidFrom_Then_OutcomeHoldsCopyOfErrors()
    {
        // Arrange
        Error[] errors = [_first, _second];

        // Act
        var result = Outcome.From(errors);
        errors[0] = _second;

        // Assert
        result.Errors.Should().Equal(_first, _second);
    }

    [Fact]
    public void Given_ErrorList_When_VoidFrom_Then_OutcomeHoldsCopyOfErrors()
    {
        // Arrange
        List<Error> errors = [_first, _second];

        // Act
        var result = Outcome.From(errors);
        errors[0] = _second;

        // Assert
        result.Errors.Should().Equal(_first, _second);
    }

    [Fact]
    public void Given_ErrorEnumerable_When_VoidFrom_Then_OutcomeHoldsErrors()
    {
        // Arrange
        IEnumerable<Error> errors = new Queue<Error>([_first, _second]);

        // Act
        var result = Outcome.From(errors);

        // Assert
        result.Errors.Should().Equal(_first, _second);
    }

    [Fact]
    public void Given_ErrorSpan_When_VoidFrom_Then_OutcomeHoldsCopyOfErrors()
    {
        // Arrange
        Error[] errors = [_first, _second];

        // Act
        var result = Outcome.From(errors.AsSpan());
        errors[0] = _second;

        // Assert
        result.Errors.Should().Equal(_first, _second);
    }

    [Fact]
    public void Given_ParamsErrors_When_VoidFrom_Then_OutcomeHoldsErrors()
    {
        // Act
        var result = Outcome.From(_first, _second);

        // Assert
        result.Errors.Should().Equal(_first, _second);
    }

    [Fact]
    public void Given_Error_When_VoidImplicitlyConverted_Then_OutcomeHoldsThatError()
    {
        // Act
        Outcome result = _first;

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Errors.Should().Equal(_first);
    }

    [Fact]
    public void Given_ErrorArray_When_VoidImplicitlyConverted_Then_OutcomeHoldsErrors()
    {
        // Arrange
        Error[] errors = [_first, _second];

        // Act
        Outcome result = errors;

        // Assert
        result.Errors.Should().Equal(_first, _second);
    }

    [Fact]
    public void Given_ErrorList_When_VoidImplicitlyConverted_Then_OutcomeHoldsErrors()
    {
        // Arrange
        List<Error> errors = [_first, _second];

        // Act
        Outcome result = errors;

        // Assert
        result.Errors.Should().Equal(_first, _second);
    }

    [Fact]
    public void Given_ErrorSpan_When_VoidImplicitlyConverted_Then_OutcomeHoldsErrors()
    {
        // Arrange
        Error[] errors = [_first, _second];

        // Act
        Outcome result = errors.AsSpan();

        // Assert
        result.Errors.Should().Equal(_first, _second);
    }

    [Fact]
    public void Given_SuccessfulVoidOutcome_When_TryGetValueErrors_Then_ReturnsFalseWithEmptyErrors()
    {
        // Arrange
        var result = new Outcome();

        // Act
        var found = result.TryGetValue(out var errors);

        // Assert
        found.Should().BeFalse();
        errors.IsDefault.Should().BeFalse();
        errors.Should().BeEmpty();
    }

    [Fact]
    public void Given_FailedVoidOutcome_When_TryGetValueErrors_Then_ReturnsErrors()
    {
        // Arrange
        Outcome result = _first;

        // Act
        var found = result.TryGetValue(out var errors);

        // Assert
        found.Should().BeTrue();
        errors.Should().Equal(_first);
    }

    [Fact]
    public void Given_SuccessfulVoidOutcome_When_HasValueRead_Then_IsFalse()
    {
        // Arrange
        var result = new Outcome();

        // Act
        var hasValue = result.HasValue;

        // Assert
        hasValue.Should().BeFalse();
    }

    [Fact]
    public void Given_FailedVoidOutcome_When_HasValueRead_Then_IsTrue()
    {
        // Arrange
        Outcome result = _first;

        // Act
        var hasValue = result.HasValue;

        // Assert
        hasValue.Should().BeTrue();
    }

    [Fact]
    public void Given_DefaultOutcome_When_Inspected_Then_HasNoValue()
    {
        // Arrange
        var result = default(Outcome<string>);

        // Act
        var hasValue = result.HasValue;

        // Assert
        result.IsSuccess.Should().BeFalse();
        hasValue.Should().BeFalse();
        result.Value.Should().BeNull();
    }

    [Fact]
    public void Given_DefaultOutcome_When_Read_Then_ErrorsAreEmptyAndTryGetValueIsFalse()
    {
        // Arrange
        var result = default(Outcome<string>);

        // Act
        var found = result.TryGetValue(out ImmutableArray<Error> errors);

        // Assert
        found.Should().BeFalse();
        result.Errors.Should().BeEmpty();
        errors.IsDefault.Should().BeFalse();
        errors.Should().BeEmpty();
    }

    [Fact]
    public void Given_DefaultOutcome_When_GetValue_Then_Throws()
    {
        // Arrange
        var result = default(Outcome<string>);

        // Act & Assert
        var act = () => result.GetValue();
        act.Should().Throw<InvalidOperationException>().WithMessage(VALUE_MESSAGE);
    }

    [Fact]
    public void Given_SuccessfulOutcome_When_ValueRead_Then_ReturnsTheValue()
    {
        // Arrange
        var result = new Outcome<string>("ok");

        // Act
        var value = result.Value;

        // Assert
        value.Should().Be("ok");
    }

    [Fact]
    public void Given_FailedOutcome_When_ValueRead_Then_ReturnsErrors()
    {
        // Arrange
        Outcome<string> result = _first;

        // Act
        var value = result.Value;

        // Assert
        value.Should().BeOfType<ImmutableArray<Error>>().Which.Should().Equal(_first);
    }

    [Fact]
    public void Given_DefaultVoidOutcome_When_Inspected_Then_IsSuccess()
    {
        // Arrange
        var result = default(Outcome);

        // Act
        var hasValue = result.HasValue;

        // Assert
        result.IsSuccess.Should().BeTrue();
        hasValue.Should().BeFalse();
    }

    [Fact]
    public void Given_SuccessfulVoidOutcome_When_ValueRead_Then_IsNull()
    {
        // Arrange
        var result = new Outcome();

        // Act
        var value = result.Value;

        // Assert
        value.Should().BeNull();
    }

    [Fact]
    public void Given_FailedVoidOutcome_When_ValueRead_Then_ReturnsErrors()
    {
        // Arrange
        Outcome result = _first;

        // Act
        var value = result.Value;

        // Assert
        value.Should().BeOfType<ImmutableArray<Error>>().Which.Should().Equal(_first);
    }

    [Fact]
    public void Given_DefaultErrorsArray_When_Constructed_Then_OutcomeIsAFailureWithAValue()
    {
        // Arrange
        ImmutableArray<Error> errors = default;
        var result = new Outcome<string>(errors);

        // Act
        var hasValue = result.HasValue;

        // Assert
        hasValue.Should().BeTrue();
        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public void Given_DefaultErrorsArray_When_TryGetValueErrors_Then_ReturnsTrueWithEmptyErrors()
    {
        // Arrange
        ImmutableArray<Error> defaultErrors = default;
        var result = new Outcome<string>(defaultErrors);

        // Act
        var found = result.TryGetValue(out ImmutableArray<Error> errors);

        // Assert
        found.Should().BeTrue();
        errors.Should().BeEmpty();
    }

    [Fact]
    public void Given_DefaultErrorsArray_When_VoidConstructed_Then_HasValueAndTryGetValueReportTheFailure()
    {
        // Arrange
        ImmutableArray<Error> defaultErrors = default;
        var result = new Outcome(defaultErrors);

        // Act
        var hasValue = result.HasValue;
        var found = result.TryGetValue(out var errors);

        // Assert
        hasValue.Should().BeTrue();
        found.Should().BeTrue();
        errors.IsDefault.Should().BeFalse();
        errors.Should().BeEmpty();
    }

    [Fact]
    public void Given_DefaultErrorsArray_When_ValueRead_Then_ReturnsEmptyErrors()
    {
        // Arrange
        ImmutableArray<Error> defaultErrors = default;
        var result = new Outcome<string>(defaultErrors);

        // Act
        var value = result.Value;

        // Assert
        value.Should().BeOfType<ImmutableArray<Error>>().Which.Should().BeEmpty();
    }

    [Fact]
    public void Given_DefaultErrorsArray_When_VoidValueRead_Then_ReturnsEmptyErrors()
    {
        // Arrange
        ImmutableArray<Error> defaultErrors = default;
        var result = new Outcome(defaultErrors);

        // Act
        var value = result.Value;

        // Assert
        value.Should().BeOfType<ImmutableArray<Error>>().Which.Should().BeEmpty();
    }
}
