using BackendChallenge.Api.Contracts.Responses;
using BackendChallenge.UnitTests.TestHost;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

namespace BackendChallenge.UnitTests;

public sealed class UsersEndpointTests : IClassFixture<ChallengeApiFactory>
{
    private readonly ChallengeApiFactory _factory;

    public UsersEndpointTests(ChallengeApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetUsers_ShouldReturnPagedResponse()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/users?pageNumber=1&pageSize=2");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<GetUsersResponse>();

        body.Should().NotBeNull();
        body!.PageNumber.Should().Be(1);
        body.PageSize.Should().Be(2);
        body.TotalCount.Should().Be(3);
        body.Users.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetUsers_LegacyRoute_ShouldAlsoWork()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/v1/users?pageNumber=1&pageSize=2");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetUsers_FilterByType_ShouldWork()
    {
        var client = _factory.CreateClient();

        var body = await client.GetFromJsonAsync<GetUsersResponse>("/users?type=special&pageNumber=1&pageSize=10");

        body.Should().NotBeNull();
        body!.TotalCount.Should().Be(1);
        body.Users.Should().ContainSingle(x => x.Type == "special");
    }

    [Fact]
    public async Task GetUsers_FilterByRegion_ShouldWork()
    {
        var client = _factory.CreateClient();

        var body = await client.GetFromJsonAsync<GetUsersResponse>("/users?region=sul&pageNumber=1&pageSize=10");

        body.Should().NotBeNull();
        body!.TotalCount.Should().Be(1);
        body.Users.Should().ContainSingle(x => x.Location.Region == "sul");
    }

    [Fact]
    public async Task GetUsers_WhenPageSizeIsGreaterThanMaximum_ShouldReturnBadRequest()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/users?pageNumber=1&pageSize=9999");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}