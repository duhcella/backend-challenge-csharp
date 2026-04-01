namespace BackendChallenge.Api.Contracts.Responses;

public sealed class GetUsersResponse
{
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public IReadOnlyCollection<ProcessedUserResponse> Users { get; init; } = [];
}
