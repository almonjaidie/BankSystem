using BankSystem.Application.Common;

namespace BankSystem.UnitTests.Application;

public class ResultTests
{
    [Fact]
    public void Failure_Has_Error()
    {
        var result = Result.Failure(Error.Validation("bad"));

        Assert.True(result.IsFailure);
        Assert.Equal("Validation", result.Error.Code);
    }

    [Fact]
    public void Success_Has_Value()
    {
        var result = Result.Success(42);

        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
    }
}
