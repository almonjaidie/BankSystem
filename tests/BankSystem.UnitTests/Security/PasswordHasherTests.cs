using BankSystem.Infrastructure.Security;

namespace BankSystem.UnitTests.Security;

public class PasswordHasherTests
{
    [Fact]
    public void Hash_And_Verify_Succeeds_For_Correct_Password()
    {
        var hasher = new Pbkdf2PasswordHasher();
        var hash = hasher.Hash("Str0ngPass!123");

        Assert.NotEqual("Str0ngPass!123", hash);
        Assert.True(hasher.Verify("Str0ngPass!123", hash));
    }

    [Fact]
    public void Verify_Fails_For_Wrong_Password()
    {
        var hasher = new Pbkdf2PasswordHasher();
        var hash = hasher.Hash("Str0ngPass!123");

        Assert.False(hasher.Verify("wrong-password", hash));
    }
}
