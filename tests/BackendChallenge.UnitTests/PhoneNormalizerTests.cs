using BackendChallenge.Api.Domain.Utils;
using FluentAssertions;
using Xunit;

namespace BackendChallenge.UnitTests;

public sealed class PhoneNormalizerTests
{
    [Theory]
    [InlineData("(86) 8370-9831", "+558683709831")]
    [InlineData("86999999999", "+5586999999999")]
    [InlineData("+55 (11) 99999-9999", "+5511999999999")]
    public void ShouldConvertToE164(string input, string expected)
    {
        var result = PhoneNormalizer.ToE164(input);
        result.Should().Be(expected);
    }

    [Fact]
    public void ShouldReturnNullWhenInputIsNull()
    {
        var result = PhoneNormalizer.ToE164(null);
        result.Should().BeNull();
    }
}
