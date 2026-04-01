using BackendChallenge.Api.Domain.Utils;
using FluentAssertions;
using Xunit;

namespace BackendChallenge.UnitTests;

public sealed class RegionResolverTests
{
    [Theory]
    [InlineData("Paraná", "sul")]
    [InlineData("São Paulo", "sudeste")]
    [InlineData("Goiás", "centro-oeste")]
    [InlineData("Amazonas", "norte")]
    public void ShouldResolveRegion(string state, string expected)
    {
        var result = RegionResolver.Resolve(state);
        result.Should().Be(expected);
    }
}
