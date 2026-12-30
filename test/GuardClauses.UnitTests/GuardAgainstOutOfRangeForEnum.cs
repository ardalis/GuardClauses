using System;
using System.ComponentModel;
using Ardalis.GuardClauses;
using Xunit;

namespace GuardClauses.UnitTests;

public class GuardAgainstOutOfRangeForEnum
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void DoesNothingGivenInRangeValue(int enumValue)
    {
        Guard.Against.EnumOutOfRange<TestEnum>(enumValue, nameof(enumValue));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    [InlineData(10)]
    public void ThrowsGivenOutOfRangeValue(int enumValue)
    {
        var exception = Assert.Throws<InvalidEnumArgumentException>(() => Guard.Against.EnumOutOfRange<TestEnum>(enumValue, nameof(enumValue)));
        Assert.Equal(nameof(enumValue), exception.ParamName);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    [InlineData(10)]
    public void ThrowsCustomExceptionWhenSuppliedGivenOutOfRangeValue(int enumValue)
    {
        Exception customException = new Exception();
        Assert.Throws<Exception>(() => Guard.Against.EnumOutOfRange<TestEnum>(enumValue, nameof(enumValue),
            exceptionCreator: () => customException));
    }


    [Theory]
    [InlineData(TestEnum.Budgie)]
    [InlineData(TestEnum.Cat)]
    [InlineData(TestEnum.Dog)]
    [InlineData(TestEnum.Fish)]
    [InlineData(TestEnum.Frog)]
    [InlineData(TestEnum.Penguin)]
    public void DoesNothingGivenInRangeEnum(TestEnum enumValue)
    {
        Guard.Against.EnumOutOfRange(enumValue, nameof(enumValue));
    }


    [Theory]
    [InlineData((TestEnum)(-1))]
    [InlineData((TestEnum)6)]
    [InlineData((TestEnum)10)]
    public void ThrowsGivenOutOfRangeEnum(TestEnum enumValue)
    {
        var exception = Assert.Throws<InvalidEnumArgumentException>(() => Guard.Against.EnumOutOfRange(enumValue, nameof(enumValue)));
        Assert.Equal(nameof(enumValue), exception.ParamName);
    }

    [Theory]
    [InlineData((TestEnum)(-1))]
    [InlineData((TestEnum)6)]
    [InlineData((TestEnum)10)]
    public void ThrowsCustomExceptionWhenSuppliedGivenOutOfRangeEnum(TestEnum enumValue)
    {
        Exception customException = new Exception();
        Assert.Throws<Exception>(() => Guard.Against.EnumOutOfRange(enumValue, nameof(enumValue),
            exceptionCreator: () => customException));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void ReturnsExpectedValueGivenInRangeValue(int enumValue)
    {
        var expected = enumValue;
        Assert.Equal(expected, Guard.Against.EnumOutOfRange<TestEnum>(enumValue, nameof(enumValue)));
    }

    [Theory]
    [InlineData(TestEnum.Budgie)]
    [InlineData(TestEnum.Cat)]
    [InlineData(TestEnum.Dog)]
    [InlineData(TestEnum.Fish)]
    [InlineData(TestEnum.Frog)]
    [InlineData(TestEnum.Penguin)]
    public void ReturnsExpectedValueGivenInRangeEnum(TestEnum enumValue)
    {
        var expected = enumValue;
        Assert.Equal(expected, Guard.Against.EnumOutOfRange(enumValue, nameof(enumValue)));
    }

    [Theory]
    [InlineData(null, "The value of argument 'parameterName' (99) is invalid for Enum type 'TestEnum'. (Parameter 'parameterName')")]
    [InlineData("Invalid enum value", "Invalid enum value")]
    public void ErrorMessageMatchesExpectedWhenInputIsEnum(string? customMessage, string? expectedMessage)
    {
        var exception = Assert.Throws<InvalidEnumArgumentException>(
            () => Guard.Against.EnumOutOfRange((TestEnum)99, "parameterName", customMessage));
        Assert.NotNull(exception);
        Assert.NotNull(exception.Message);
        Assert.Equal(expectedMessage, exception.Message);
    }

    [Theory]
    [InlineData(null, "The value of argument 'xyz' (99) is invalid for Enum type 'TestEnum'. (Parameter 'xyz')")]
    [InlineData("Invalid enum value", "Invalid enum value")]
    public void ErrorMessageMatchesExpectedWhenInputIsEnumAndParamNameNotExplicitlyProvided(string? customMessage, string? expectedMessage)
    {
        var xyz = (TestEnum)99;
        var exception = Assert.Throws<InvalidEnumArgumentException>(
            () => Guard.Against.EnumOutOfRange(xyz, message: customMessage));

        Assert.NotNull(exception);
        Assert.NotNull(exception.Message);
        Assert.Equal(expectedMessage, exception.Message);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData(null, "Please provide correct value")]
    [InlineData("SomeParameter", null)]
    [InlineData(null, "Value must be correct")]
    public void ExceptionParamNameMatchesExpectedWhenInputIsEnum(string? expectedParamName, string? customMessage)
    {
        var exception = Assert.Throws<InvalidEnumArgumentException>(
            () => Guard.Against.EnumOutOfRange((TestEnum)99, expectedParamName, customMessage));
        Assert.NotNull(exception);
        Assert.Equal(expectedParamName, exception.ParamName);
    }

    [Theory]
    [InlineData(null, "The value of argument 'parameterName' (99) is invalid for Enum type 'TestEnum'. (Parameter 'parameterName')")]
    [InlineData("Invalid enum value", "Invalid enum value")]
    public void ErrorMessageMatchesExpectedWhenInputIsInt(string? customMessage, string? expectedMessage)
    {
        var exception = Assert.Throws<InvalidEnumArgumentException>(
            () => Guard.Against.EnumOutOfRange<TestEnum>(99, "parameterName", customMessage));
        Assert.NotNull(exception);
        Assert.NotNull(exception.Message);
        Assert.Equal(expectedMessage, exception.Message);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData(null, "Please provide correct value")]
    [InlineData("SomeParameter", null)]
    [InlineData(null, "Value must be correct")]
    public void ExceptionParamNameMatchesExpectedWhenInputIsInt(string? expectedParamName, string? customMessage)
    {
        var exception = Assert.Throws<InvalidEnumArgumentException>(
            () => Guard.Against.EnumOutOfRange<TestEnum>(99, expectedParamName, customMessage));
        Assert.NotNull(exception);
        Assert.Equal(expectedParamName, exception.ParamName);
    }
    [Theory]
    [InlineData(TestFlagsEnum.Read | TestFlagsEnum.Write)]
    [InlineData(TestFlagsEnum.Read | TestFlagsEnum.Execute)]
    [InlineData(TestFlagsEnum.Read | TestFlagsEnum.Write | TestFlagsEnum.Execute)]
    public void DoesNothingGivenValidFlagsCombination(TestFlagsEnum enumValue)
    {
        var actual = Guard.Against.EnumOutOfRange(enumValue, nameof(enumValue));

        Assert.Equal(enumValue, actual);
    }

    [Theory]
    [InlineData(3)] // Read | Write
    [InlineData(5)] // Read | Execute
    [InlineData(7)] // Read | Write | Execute
    public void DoesNothingGivenValidFlagsCombinationAsInt(int enumValue)
    {
        var actual = Guard.Against.EnumOutOfRange<TestFlagsEnum>(enumValue, nameof(enumValue));

        Assert.Equal(enumValue, actual);
    }

    [Theory]
    [InlineData((TestFlagsEnum)8)]
    [InlineData(TestFlagsEnum.Read | (TestFlagsEnum)8)]
    [InlineData((TestFlagsEnum)(-1))]
    public void ThrowsGivenFlagsCombinationWithUndefinedBit(TestFlagsEnum enumValue)
    {
        var exception = Assert.Throws<InvalidEnumArgumentException>(() =>
            Guard.Against.EnumOutOfRange(enumValue, nameof(enumValue)));
        Assert.Equal(nameof(enumValue), exception.ParamName);
    }

    [Theory]
    [InlineData(8)]
    [InlineData(9)] // Read | undefined bit
    [InlineData(-1)]
    public void ThrowsGivenFlagsCombinationWithUndefinedBitAsInt(int enumValue)
    {
        var exception = Assert.Throws<InvalidEnumArgumentException>(() =>
            Guard.Against.EnumOutOfRange<TestFlagsEnum>(enumValue, nameof(enumValue)));
        Assert.Equal(nameof(enumValue), exception.ParamName);
    }

    [Fact]
    public void DoesNothingGivenValidLongFlagsCombination()
    {
        var enumValue = TestLongFlagsEnum.Low | TestLongFlagsEnum.High;

        var actual = Guard.Against.EnumOutOfRange(enumValue, nameof(enumValue));

        Assert.Equal(enumValue, actual);
    }

    [Fact]
    public void ThrowsGivenLongFlagsCombinationWithUndefinedBit()
    {
        var enumValue = TestLongFlagsEnum.Low | (TestLongFlagsEnum)(1L << 41);

        Assert.Throws<InvalidEnumArgumentException>(() =>
            Guard.Against.EnumOutOfRange(enumValue, nameof(enumValue)));
    }
}


public enum TestEnum
{
    Cat = 0,
    Dog = 1,
    Fish = 2,
    Budgie = 3,
    Penguin = 4,
    Frog = 5
}

[Flags]
public enum TestFlagsEnum
{
    None = 0,
    Read = 1,
    Write = 2,
    Execute = 4
}

[Flags]
public enum TestLongFlagsEnum : long
{
    None = 0,
    Low = 1,
    High = 1L << 40
}
