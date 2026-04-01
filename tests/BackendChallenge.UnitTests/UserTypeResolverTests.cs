using BackendChallenge.Api.Domain.Utils;
using FluentAssertions;
using Xunit;

namespace BackendChallenge.UnitTests;

public sealed class UserTypeResolverTests
{
    [Fact]
    public void ShouldReturnSpecialWhenInsideFirstSpecialBox()
    {
        var result = UserTypeResolver.Resolve("-40.000000", "-10.000000");
        result.Should().Be("special");
    }

    [Fact]
    public void ShouldReturnNormalWhenInsideNormalBox()
    {
        var result = UserTypeResolver.Resolve("-50.000000", "-30.000000");
        result.Should().Be("normal");
    }

    [Fact]
    public void ShouldReturnLaboriousWhenOutsideAllBoxes()
    {
        var result = UserTypeResolver.Resolve("0", "0");
        result.Should().Be("laborious");
    }
}
