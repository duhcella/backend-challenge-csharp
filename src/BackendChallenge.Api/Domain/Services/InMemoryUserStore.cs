using BackendChallenge.Api.Contracts.Responses;

namespace BackendChallenge.Api.Domain.Services;

public sealed class InMemoryUserStore
{
    private IReadOnlyCollection<ProcessedUserResponse> _users = [];

    public int Count => _users.Count;

    public IReadOnlyCollection<ProcessedUserResponse> GetAll() => _users;

    public void SetUsers(IReadOnlyCollection<ProcessedUserResponse> users)
    {
        _users = users;
    }
}