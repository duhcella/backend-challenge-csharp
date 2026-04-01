namespace BackendChallenge.Api.Contracts.Requests;

public sealed class UserQueryRequest
{
    public string? Region { get; init; }
    public string? Type { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
}