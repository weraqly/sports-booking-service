using SportsBooking.Infrastructure.Security;

namespace SportsBooking.Tests.Security;

public class PasswordHasherTests
{
    private readonly Pbkdf2PasswordHasher _hasher = new();

    [Fact]
    public void Hash_IsSaltedAndVerifiable()
    {
        var first = _hasher.Hash("Secret123");
        var second = _hasher.Hash("Secret123");

        Assert.NotEqual(first, second);
        Assert.True(_hasher.Verify("Secret123", first));
        Assert.False(_hasher.Verify("Secret124", first));
    }

    [Theory]
    [InlineData("")]
    [InlineData("plain-text")]
    [InlineData("PBKDF2-SHA256.abc.salt.key")]
    [InlineData("PBKDF2-SHA256.1000.@@@.###")]
    public void Verify_MalformedHash_ReturnsFalse(string hash)
    {
        Assert.False(_hasher.Verify("Secret123", hash));
    }
}
